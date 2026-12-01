using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace DesignApp.IntegrationTests;

/// <summary>
/// The built-in library over HTTP: the designs are listed with their layouts' photos, and a layout's photo is read into
/// a room plan of the visitor, guest or not, as an upload's would be.
/// </summary>
/// <param name="factory">The API running against test containers.</param>
public class LibraryApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Password = "correct horse battery";

    [Fact]
    public async Task The_library_lists_its_designs_with_photos()
    {
        using var browser = factory.CreateClient();
        var design = await FirstDesignAsync(browser);

        Assert.False(string.IsNullOrWhiteSpace(design.Name));
        using var cover = await browser.GetAsync(design.CoverUrl);

        Assert.Equal(HttpStatusCode.OK, cover.StatusCode);
        Assert.Equal(DesignApp.Application.Constants.ContentTypes.Jpeg, cover.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.NotFound, (await browser.GetAsync("/api/library/no-such-design/cover")).StatusCode);
        var room = Assert.IsType<LibraryRoomDto>(design.Rooms[0]);
        var layout = Assert.IsType<LibraryLayoutDto>(room.Layouts[0]);

        Assert.True(layout.Width > 0 && layout.Height > 0);
        using var photo = await browser.GetAsync(layout.PhotoUrl);

        Assert.Equal(HttpStatusCode.OK, photo.StatusCode);
        Assert.Equal(DesignApp.Application.Constants.ContentTypes.Jpeg, photo.Content.Headers.ContentType?.MediaType);
        Assert.True(photo.Headers.CacheControl?.Public);
        using var thumbnail = await browser.GetAsync(layout.ThumbnailUrl);

        Assert.Equal(HttpStatusCode.OK, thumbnail.StatusCode);
        Assert.Equal(DesignApp.Application.Constants.ContentTypes.Jpeg, thumbnail.Content.Headers.ContentType?.MediaType);
        Assert.True(thumbnail.Content.Headers.ContentLength < photo.Content.Headers.ContentLength / 4, "The thumbnail is much smaller than the photo.");
        Assert.Equal(HttpStatusCode.NotFound, (await browser.GetAsync($"/api/library/{design.Id}/{room.Id}/no-such-layout/photo")).StatusCode);
    }

    [Fact]
    public async Task A_guest_reads_a_layout_into_a_plan_linked_to_a_room_of_their_own()
    {
        using var guest = factory.CreateClient();
        var design = await FirstDesignAsync(guest);
        var source = design.Rooms[0];
        var layout = source.Layouts[^1];

        using var built = await guest.PostAsync($"/api/library/{design.Id}/{source.Id}/{layout.Id}/plan", null);

        Assert.Equal(HttpStatusCode.Created, built.StatusCode);
        var plan = (await built.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("plan");
        var roomId = plan.GetProperty("fromRoomId").GetGuid();
        var room = await guest.GetFromJsonAsync<JsonElement>($"/api/rooms/{roomId}");

        Assert.NotEmpty(plan.GetProperty("items").EnumerateArray());
        Assert.Equal($"{design.Id}/{source.Id}/{layout.Id}", room.GetProperty("libraryRoom").GetString());
        Assert.Equal((layout.Width, layout.Height), (room.GetProperty("width").GetInt32(), room.GetProperty("height").GetInt32()));
        Assert.Equal(HttpStatusCode.OK, (await guest.GetAsync(room.GetProperty("photoUrl").GetString())).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await guest.GetAsync($"/api/plans/{plan.GetProperty("id").GetGuid()}")).StatusCode);

        // The room and the plan are the guest's own.
        using var other = factory.CreateClient();

        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync($"/api/rooms/{roomId}")).StatusCode);
    }

    [Fact]
    public async Task A_layout_read_for_a_new_design_puts_the_plan_in_it()
    {
        using var account = factory.CreateClient();

        (await account.PostAsJsonAsync("/api/account/sign-up", new { email = $"library-{Guid.NewGuid():N}@example.com", password = Password })).EnsureSuccessStatusCode();
        var design = await FirstDesignAsync(account);
        var source = design.Rooms[0];

        using var built = await account.PostAsJsonAsync($"/api/library/{design.Id}/{source.Id}/{source.Layouts[0].Id}/plan",
            new { newDesign = new { name = "From the library", description = "" } });

        Assert.Equal(HttpStatusCode.Created, built.StatusCode);
        var plan = (await built.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("plan");

        Assert.Equal(JsonValueKind.Null, plan.GetProperty("designId").ValueKind); // made with its first photo
    }

    [Fact]
    public async Task Unknown_layouts_rooms_and_designs_are_not_found()
    {
        using var browser = factory.CreateClient();
        var design = await FirstDesignAsync(browser);
        var room = design.Rooms[0];

        Assert.Equal(HttpStatusCode.NotFound, (await browser.PostAsync($"/api/library/{design.Id}/{room.Id}/no-such-layout/plan", null)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await browser.PostAsync($"/api/library/{design.Id}/no-such-room/1/plan", null)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await browser.PostAsync("/api/library/no-such-design/kitchen/1/plan", null)).StatusCode);
    }

    [Fact]
    public async Task An_unknown_ai_is_refused()
    {
        using var browser = factory.CreateClient();
        var design = await FirstDesignAsync(browser);

        using var refused = await browser.PostAsync($"/api/library/{design.Id}/{design.Rooms[0].Id}/{design.Rooms[0].Layouts[0].Id}/plan?ai=Magic", null);

        Assert.Equal(HttpStatusCode.BadRequest, refused.StatusCode);
    }

    [Fact]
    public async Task The_old_copy_routes_are_gone()
    {
        using var browser = factory.CreateClient();
        var design = await FirstDesignAsync(browser);
        var room = design.Rooms[0];

        Assert.Equal(HttpStatusCode.NotFound, (await browser.PostAsync($"/api/library/{design.Id}/{room.Id}/{room.Layouts[0].Id}/copy", null)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await browser.PostAsync($"/api/library/{design.Id}/copy", null)).StatusCode);
    }

    /// <summary>The first library design, which every test uses.</summary>
    /// <param name="browser">The client.</param>
    private static async Task<LibraryDesignDto> FirstDesignAsync(HttpClient browser)
    {
        var designs = await browser.GetFromJsonAsync<List<LibraryDesignDto>>("/api/library");

        Assert.NotNull(designs);

        return Assert.IsType<LibraryDesignDto>(designs.FirstOrDefault(), exactMatch: false);
    }

    /// <summary>A library design as a client reads it.</summary>
    private sealed record LibraryDesignDto(string Id, string Name, string Style, string Description, string CoverUrl, List<LibraryRoomDto> Rooms);

    /// <summary>A library room as a client reads it.</summary>
    private sealed record LibraryRoomDto(string Id, string Title, List<LibraryLayoutDto> Layouts);

    /// <summary>A layout of a library room as a client reads it.</summary>
    private sealed record LibraryLayoutDto(string Id, string PhotoUrl, string ThumbnailUrl, int Width, int Height);
}
