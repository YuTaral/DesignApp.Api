using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using DesignApp.Application.UseCases;
using DesignApp.Domain.Entities;
using DesignApp.Tests;
using Microsoft.Extensions.DependencyInjection;

namespace DesignApp.IntegrationTests;

/// <summary>
/// End-to-end tests of designs over HTTP: a design has a name, a description and one or more rooms;
/// rooms are only kept inside a design; guests and other accounts can't touch them; invalid input is
/// refused; unsaved uploads are deleted after a day.
/// </summary>
/// <param name="factory">The API running against test containers.</param>
public class DesignApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Password = "correct horse battery";

    [Fact]
    public async Task Guests_must_sign_in_to_save_or_see_designs()
    {
        using var guest = factory.CreateClient();
        var room = await UploadedRoomAsync(guest);

        Assert.Equal(HttpStatusCode.Unauthorized, (await guest.GetAsync("/api/designs")).StatusCode);
        using var save = await guest.PostAsJsonAsync("/api/designs", new { roomId = room.Id, name = "Mine" });

        Assert.Equal(HttpStatusCode.Unauthorized, save.StatusCode);
    }

    [Fact]
    public async Task A_design_is_created_described_and_given_more_rooms()
    {
        using var browser = await SignedUpAsync();
        var kitchen = await UploadedRoomAsync(browser);
        var bedroom = await UploadedRoomAsync(browser);

        using var created = await browser.PostAsJsonAsync("/api/designs", new
        {
            roomId = kitchen.Id,
            name = "  Flat makeover  ",
            description = "  Calm greens  ",
        });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var design = (await created.Content.ReadFromJsonAsync<DesignDto>())!;

        Assert.Equal(("Flat makeover", "Calm greens"), (design.Name, design.Description));
        var first = Assert.Single(design.Rooms);

        Assert.Equal((kitchen.Id, DesignApp.Api.Constants.Routes.RoomPhotoUrl(kitchen.Id)), (first.RoomId, first.PhotoUrl));

        var added = await OkAsync(await browser.PostAsJsonAsync($"/api/designs/{design.Id}/rooms", new { roomId = bedroom.Id }));

        Assert.Equal([kitchen.Id, bedroom.Id], added.Rooms.Select(r => r.RoomId));

        var renamed = await OkAsync(await browser.PutAsJsonAsync($"/api/designs/{design.Id}", new { name = "Whole flat", description = "" }));

        Assert.Equal(("Whole flat", ""), (renamed.Name, renamed.Description));

        var listed = Assert.Single((await browser.GetFromJsonAsync<List<DesignDto>>("/api/designs"))!);

        Assert.Equal((design.Id, 2), (listed.Id, listed.Rooms.Count));
    }

    [Fact]
    public async Task Removing_a_room_deletes_it_and_the_last_room_stays()
    {
        using var browser = await SignedUpAsync();
        var kitchen = await UploadedRoomAsync(browser);
        var bedroom = await UploadedRoomAsync(browser);
        var design = await CreateAsync(browser, kitchen.Id, "Flat");

        await OkAsync(await browser.PostAsJsonAsync($"/api/designs/{design.Id}/rooms", new { roomId = bedroom.Id }));

        var left = await OkAsync(await browser.DeleteAsync($"/api/designs/{design.Id}/rooms/{kitchen.Id}"));

        Assert.Equal([bedroom.Id], left.Rooms.Select(r => r.RoomId));
        Assert.Equal(HttpStatusCode.NotFound, (await browser.GetAsync($"/api/rooms/{kitchen.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await browser.GetAsync($"/api/rooms/{kitchen.Id}/photo")).StatusCode);
        Assert.Equal(DesignApp.Domain.Constants.Messages.LastRoom,
            await ProblemAsync(await browser.DeleteAsync($"/api/designs/{design.Id}/rooms/{bedroom.Id}")));
    }

    [Fact]
    public async Task Deleting_a_design_deletes_its_rooms()
    {
        using var browser = await SignedUpAsync();
        var kitchen = await UploadedRoomAsync(browser);
        var design = await CreateAsync(browser, kitchen.Id, "Short-lived");

        Assert.Equal(HttpStatusCode.NoContent, (await browser.DeleteAsync($"/api/designs/{design.Id}")).StatusCode);

        Assert.Equal(HttpStatusCode.NotFound, (await browser.GetAsync($"/api/designs/{design.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await browser.GetAsync($"/api/rooms/{kitchen.Id}")).StatusCode);
    }

    [Fact]
    public async Task A_room_belongs_to_one_design_only()
    {
        using var browser = await SignedUpAsync();
        var kitchen = await UploadedRoomAsync(browser);
        var design = await CreateAsync(browser, kitchen.Id, "First");

        Assert.Equal(DesignApp.Application.Constants.Messages.RoomInADesign,
            await ProblemAsync(await browser.PostAsJsonAsync("/api/designs", new { roomId = kitchen.Id, name = "Second" })));
        Assert.Equal(DesignApp.Application.Constants.Messages.RoomInADesign,
            await ProblemAsync(await browser.PostAsJsonAsync($"/api/designs/{design.Id}/rooms", new { roomId = kitchen.Id })));
    }

    [Fact]
    public async Task Another_account_can_not_touch_a_design_or_use_someone_elses_room()
    {
        using var owner = await SignedUpAsync();
        var room = await UploadedRoomAsync(owner);
        var design = await CreateAsync(owner, room.Id, "Mine");

        using var other = await SignedUpAsync();
        var theirRoom = await UploadedRoomAsync(other);

        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync($"/api/designs/{design.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.PutAsJsonAsync($"/api/designs/{design.Id}", new { name = "Theirs" })).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.DeleteAsync($"/api/designs/{design.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.PostAsJsonAsync($"/api/designs/{design.Id}/rooms", new { roomId = theirRoom.Id })).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.DeleteAsync($"/api/designs/{design.Id}/rooms/{room.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.PostAsJsonAsync("/api/designs", new { roomId = room.Id, name = "Copy" })).StatusCode);
        Assert.Empty((await other.GetFromJsonAsync<List<DesignDto>>("/api/designs"))!);
        Assert.Equal("Mine", (await owner.GetFromJsonAsync<DesignDto>($"/api/designs/{design.Id}"))!.Name);
    }

    [Fact]
    public async Task A_room_made_as_a_guest_can_be_saved_after_signing_up()
    {
        using var browser = factory.CreateClient();
        var room = await UploadedRoomAsync(browser);

        (await browser.PostAsJsonAsync("/api/account/sign-up", new { email = NewEmail(), password = Password })).EnsureSuccessStatusCode();

        using var created = await browser.PostAsJsonAsync("/api/designs", new { roomId = room.Id, name = "From my guest visit" });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
    }

    [Fact]
    public async Task Invalid_details_are_refused()
    {
        using var browser = await SignedUpAsync();
        var room = await UploadedRoomAsync(browser);

        async Task<string?> Refused(object body)
        {
            var response = await browser.PostAsJsonAsync("/api/designs", body);

            return await ProblemAsync(response);
        }

        Assert.Equal(DesignApp.Domain.Constants.Messages.NameLength, await Refused(new { roomId = room.Id, name = "  " }));
        Assert.Equal(DesignApp.Domain.Constants.Messages.DescriptionLength, await Refused(new { roomId = room.Id, name = "x", description = new string('d', DesignApp.Domain.Constants.Designs.MaxDescriptionLength + 1) }));
    }

    [Fact]
    public async Task Uploads_not_saved_to_a_design_within_a_day_are_deleted()
    {
        using var browser = await SignedUpAsync();
        var saved = await UploadedRoomAsync(browser);
        var unsaved = await UploadedRoomAsync(browser);

        await CreateAsync(browser, saved.Id, "Kept");
        var dayAndAHourAgo = DateTimeOffset.UtcNow.AddHours(-25);

        await factory.AgeRoomAsync(saved.Id, dayAndAHourAgo);
        await factory.AgeRoomAsync(unsaved.Id, dayAndAHourAgo);

        using (var scope = factory.Services.CreateScope())
            Assert.True(await scope.ServiceProvider.GetRequiredService<DeleteUnsavedRooms>().HandleAsync(CancellationToken.None) >= 1);

        Assert.Equal(HttpStatusCode.NotFound, (await browser.GetAsync($"/api/rooms/{unsaved.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await browser.GetAsync($"/api/rooms/{unsaved.Id}/photo")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await browser.GetAsync($"/api/rooms/{saved.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await browser.GetAsync($"/api/rooms/{saved.Id}/photo")).StatusCode);
    }

    [Fact]
    public async Task The_palettes_list_RAL_Classic_for_everyone()
    {
        using var guest = factory.CreateClient();

        using var response = await guest.GetAsync("/api/palettes");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(DesignApp.Api.Constants.Http.LibraryCache, response.Headers.CacheControl?.ToString());
        var palettes = (await response.Content.ReadFromJsonAsync<List<PaletteDto>>())!;
        var ral = Assert.Single(palettes, p => p.Id == "ral-classic");

        Assert.Contains(new PaintDto("ral-classic/9010", "RAL 9010", "Pure white", "#F7F9EF"), ral.Paints);
    }

    [Fact]
    public async Task A_room_built_from_a_design_is_the_designs_and_another_users_design_is_refused()
    {
        using var browser = await SignedUpAsync();
        using var stranger = await SignedUpAsync();
        var kitchen = await UploadedRoomAsync(browser);
        using var created = await browser.PostAsJsonAsync("/api/designs", new { roomId = kitchen.Id, name = "Flat" });
        var design = (await created.Content.ReadFromJsonAsync<DesignDto>())!;
        var room = new { roomType = "Bedroom", width = 4.0, length = 4.0, height = 2.6, wallColor = "#E8E2D6", floorColor = "#B89B7A", designId = design.Id };

        using var built = await browser.PostAsJsonAsync("/api/plans", room);
        var plan = await built.Content.ReadFromJsonAsync<JsonElement>();
        using var refused = await stranger.PostAsJsonAsync("/api/plans", room);
        var problem = await refused.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.Created, built.StatusCode);
        Assert.Equal(design.Id, plan.GetProperty("designId").GetGuid());
        Assert.Equal(HttpStatusCode.BadRequest, refused.StatusCode);
        Assert.Equal(DesignApp.Application.Constants.Messages.PlanDesignMissing, problem.GetProperty("detail").GetString());
    }

    /// <summary>A fresh email, so tests sharing the database don't collide.</summary>
    private static string NewEmail()
    {
        return $"designer-{Guid.NewGuid():N}@example.com";
    }

    /// <summary>A browser signed in to a new account.</summary>
    private async Task<HttpClient> SignedUpAsync()
    {
        var browser = factory.CreateClient();

        (await browser.PostAsJsonAsync("/api/account/sign-up", new { email = NewEmail(), password = Password })).EnsureSuccessStatusCode();

        return browser;
    }

    /// <summary>Creates a design with one room and no colors.</summary>
    private static async Task<DesignDto> CreateAsync(HttpClient browser, Guid roomId, string name)
    {
        using var created = await browser.PostAsJsonAsync("/api/designs", new { roomId, name });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        return (await created.Content.ReadFromJsonAsync<DesignDto>())!;
    }

    /// <summary>Reads a 200 design response.</summary>
    /// <param name="response">The response; disposed here.</param>
    private static async Task<DesignDto> OkAsync(HttpResponseMessage response)
    {
        using (response)
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            return (await response.Content.ReadFromJsonAsync<DesignDto>())!;
        }
    }

    /// <summary>The detail of a refused request, checking it was refused with 400.</summary>
    /// <param name="response">The response; disposed here.</param>
    private static async Task<string?> ProblemAsync(HttpResponseMessage response)
    {
        using (response)
        {
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("detail").GetString();
        }
    }

    /// <summary>Uploads a photo as the browser.</summary>
    /// <param name="browser">The client, with its own cookies.</param>
    /// <returns>The room.</returns>
    private static async Task<UploadedRoom> UploadedRoomAsync(HttpClient browser)
    {
        using var content = new ByteArrayContent(TestImages.Create(1200, 800));

        content.Headers.ContentType = new MediaTypeHeaderValue(DesignApp.Application.Constants.ContentTypes.Jpeg);
        using var form = new MultipartFormDataContent { { content, "photo", "room.jpg" } };
        using var upload = await browser.PostAsync("/api/rooms", form);

        upload.EnsureSuccessStatusCode();
        var id = (await upload.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();

        return new UploadedRoom(id);
    }

    /// <summary>An uploaded room.</summary>
    /// <param name="Id">The room's id.</param>
    private sealed record UploadedRoom(Guid Id);

    /// <summary>A design as a client reads it.</summary>
    private sealed record DesignDto(Guid Id, string Name, string Description, DateTimeOffset UpdatedAt, List<DesignRoomDto> Rooms);

    /// <summary>One room of a design as a client reads it.</summary>
    private sealed record DesignRoomDto(Guid RoomId, string PhotoUrl);

    /// <summary>A palette as a client reads it.</summary>
    private sealed record PaletteDto(string Id, string Name, string Notice, List<PaintDto> Paints);

    /// <summary>One paint as a client reads it.</summary>
    private sealed record PaintDto(string Ref, string Code, string Name, string Color);
}
