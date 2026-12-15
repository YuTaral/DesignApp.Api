using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using DesignApp.Tests;

namespace DesignApp.IntegrationTests;

/// <summary>
/// End-to-end tests of the public gallery over HTTP: only what its maker made public is listed, anyone can browse and
/// open it, and it can be searched, filtered, sorted and paged.
/// </summary>
/// <param name="factory">The API running against test containers.</param>
public class GalleryApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Password = "correct horse battery";

    [Fact]
    public async Task A_design_is_listed_only_while_public_and_opens_for_guests()
    {
        using var owner = await SignedUpAsync();
        using var guest = factory.CreateClient();
        var token = Token();
        var room = await UploadedRoomAsync(owner);
        var design = await CreateDesignAsync(owner, room, $"Sunny flat {token}");

        Assert.Empty((await BrowseAsync(guest, $"q={token}")).Items);
        Assert.Equal(HttpStatusCode.NotFound, (await guest.GetAsync($"/api/gallery/designs/{design}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await guest.GetAsync($"/api/gallery/rooms/{room}/photo")).StatusCode);

        (await owner.PutAsJsonAsync($"/api/designs/{design}/public", new { isPublic = true })).EnsureSuccessStatusCode();
        var listed = await BrowseAsync(guest, $"q={token}");
        var entry = Assert.Single(listed.Items);

        Assert.Equal(("Design", design, 1), (entry.Kind, entry.Id, entry.Count));
        Assert.Equal(HttpStatusCode.OK, (await guest.GetAsync(entry.CoverUrl)).StatusCode);

        var opened = (await guest.GetFromJsonAsync<GalleryDesignDto>($"/api/gallery/designs/{design}"))!;
        var photo = Assert.Single(Assert.Single(opened.Rooms).Photos);

        Assert.Equal($"Sunny flat {token}", opened.Name);
        Assert.Equal(HttpStatusCode.OK, (await guest.GetAsync(photo.Url)).StatusCode);

        (await owner.PutAsJsonAsync($"/api/designs/{design}/public", new { isPublic = false })).EnsureSuccessStatusCode();

        Assert.Empty((await BrowseAsync(guest, $"q={token}")).Items);
        Assert.Equal(HttpStatusCode.NotFound, (await guest.GetAsync($"/api/gallery/designs/{design}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await guest.GetAsync(photo.Url)).StatusCode);
    }

    [Fact]
    public async Task Only_the_owner_with_an_account_can_make_something_public()
    {
        using var owner = await SignedUpAsync();
        using var stranger = await SignedUpAsync();
        using var guest = factory.CreateClient();
        var room = await UploadedRoomAsync(owner);
        var design = await CreateDesignAsync(owner, room, "Private");
        var guestRoom = await UploadedRoomAsync(guest);

        Assert.Equal(HttpStatusCode.NotFound, (await stranger.PutAsJsonAsync($"/api/designs/{design}/public", new { isPublic = true })).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await stranger.PutAsJsonAsync($"/api/rooms/{room}/public", new { isPublic = true })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await guest.PutAsJsonAsync($"/api/rooms/{guestRoom}/public", new { isPublic = true })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await guest.PutAsJsonAsync($"/api/designs/{design}/public", new { isPublic = true })).StatusCode);
    }

    [Fact]
    public async Task A_room_can_be_public_on_its_own_and_a_public_designs_room_opens()
    {
        using var owner = await SignedUpAsync();
        using var guest = factory.CreateClient();
        var token = Token();
        var alone = await UploadedRoomAsync(owner);
        var inside = await UploadedRoomAsync(owner);
        var design = await CreateDesignAsync(owner, inside, $"Home {token}");

        Assert.Equal(HttpStatusCode.NotFound, (await guest.GetAsync($"/api/gallery/rooms/{alone}")).StatusCode);

        (await owner.PutAsJsonAsync($"/api/rooms/{alone}/public", new { isPublic = true })).EnsureSuccessStatusCode();
        var room = (await guest.GetFromJsonAsync<GalleryRoomDto>($"/api/gallery/rooms/{alone}"))!;

        Assert.Equal(HttpStatusCode.OK, (await guest.GetAsync(Assert.Single(room.Photos).Url)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await guest.GetAsync($"/api/gallery/rooms/{inside}")).StatusCode);

        (await owner.PutAsJsonAsync($"/api/designs/{design}/public", new { isPublic = true })).EnsureSuccessStatusCode();

        Assert.Equal(HttpStatusCode.OK, (await guest.GetAsync($"/api/gallery/rooms/{inside}")).StatusCode);

        var rooms = await BrowseAsync(guest, "kind=Room");
        var designs = await BrowseAsync(guest, $"kind=Design&q={token}");

        Assert.Contains(rooms.Items, e => e.Id == alone && e.Kind == "Room");
        Assert.DoesNotContain(rooms.Items, e => e.Id == design);
        Assert.All(designs.Items, e => Assert.Equal("Design", e.Kind));
        Assert.Equal(design, Assert.Single(designs.Items).Id);
    }

    [Fact]
    public async Task The_gallery_is_searched_sorted_and_paged_twenty_to_a_page()
    {
        using var owner = await SignedUpAsync();
        using var guest = factory.CreateClient();
        var token = Token();

        for (var i = 0; i < 21; i++)
        {
            var room = await UploadedRoomAsync(owner);
            var design = await CreateDesignAsync(owner, room, $"{token} home {i:00}");

            (await owner.PutAsJsonAsync($"/api/designs/{design}/public", new { isPublic = true })).EnsureSuccessStatusCode();
        }

        var first = await BrowseAsync(guest, $"q={token}&sort=Title");
        var second = await BrowseAsync(guest, $"q={token}&sort=Title&page=2");
        var beyond = await BrowseAsync(guest, $"q={token}&page=9");
        var huge = await BrowseAsync(guest, $"q={token}&page=2147483647");
        var newest = await BrowseAsync(guest, $"q={token.ToUpperInvariant()}&sort=Newest");
        var oldest = await BrowseAsync(guest, $"q={token}&sort=Oldest");

        Assert.Equal((21, 20, 2, 20), (first.Total, first.Items.Count, first.TotalPages, first.PageSize));
        Assert.Equal($"{token} home 00", first.Items[0].Title);
        Assert.Equal($"{token} home 20", Assert.Single(second.Items).Title);
        Assert.Empty(beyond.Items);
        Assert.Equal(21, beyond.Total);
        Assert.Empty(huge.Items);
        Assert.Equal($"{token} home 20", newest.Items[0].Title);
        Assert.Equal($"{token} home 00", oldest.Items[0].Title);
    }

    [Fact]
    public async Task Search_treats_percent_and_underscore_as_plain_text()
    {
        using var owner = await SignedUpAsync();
        using var guest = factory.CreateClient();
        var token = Token();
        var plain = await CreateDesignAsync(owner, await UploadedRoomAsync(owner), $"{token} fifty");
        var percent = await CreateDesignAsync(owner, await UploadedRoomAsync(owner), $"{token} 50% off");

        foreach (var id in new[] { plain, percent })
        {
            (await owner.PutAsJsonAsync($"/api/designs/{id}/public", new { isPublic = true })).EnsureSuccessStatusCode();
        }

        var found = await BrowseAsync(guest, $"q={Uri.EscapeDataString($"{token} 50%")}");

        Assert.Equal(percent, Assert.Single(found.Items).Id);
        Assert.Empty((await BrowseAsync(guest, $"q={Uri.EscapeDataString($"{token}_fifty")}")).Items);
        Assert.Equal(HttpStatusCode.BadRequest, (await guest.GetAsync("/api/gallery?kind=Castle")).StatusCode);
    }

    /// <summary>A word no other test's design has, to find only this test's designs.</summary>
    private static string Token()
    {
        return $"t{Guid.NewGuid():N}"[..12];
    }

    /// <summary>A browser signed in to a new account.</summary>
    private async Task<HttpClient> SignedUpAsync()
    {
        var browser = factory.CreateClient();

        (await browser.PostAsJsonAsync("/api/account/sign-up", new { email = $"gallery-{Guid.NewGuid():N}@example.com", password = Password })).EnsureSuccessStatusCode();

        return browser;
    }

    /// <summary>Reads a page of the gallery.</summary>
    /// <param name="browser">The client.</param>
    /// <param name="query">The query string.</param>
    private static async Task<GalleryPageDto> BrowseAsync(HttpClient browser, string query)
    {
        var page = await browser.GetFromJsonAsync<GalleryPageDto>($"/api/gallery?{query}");

        return page!;
    }

    /// <summary>Creates a design with one room.</summary>
    /// <returns>The design's id.</returns>
    private static async Task<Guid> CreateDesignAsync(HttpClient browser, Guid roomId, string name)
    {
        using var created = await browser.PostAsJsonAsync("/api/designs", new { roomId, name });

        created.EnsureSuccessStatusCode();

        return (await created.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }

    /// <summary>Uploads a photo as the browser.</summary>
    /// <returns>The room's id.</returns>
    private static async Task<Guid> UploadedRoomAsync(HttpClient browser)
    {
        using var content = new ByteArrayContent(TestImages.Create(1200, 800));

        content.Headers.ContentType = new MediaTypeHeaderValue(DesignApp.Application.Constants.ContentTypes.Jpeg);
        using var form = new MultipartFormDataContent { { content, "photo", "room.jpg" } };
        using var upload = await browser.PostAsync("/api/rooms", form);

        upload.EnsureSuccessStatusCode();

        return (await upload.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }

    private sealed record GalleryPageDto(List<GalleryEntryDto> Items, int Total, int Page, int PageSize, int TotalPages);

    private sealed record GalleryEntryDto(string Kind, Guid Id, string Title, int Count, string CoverUrl);

    private sealed record GalleryPhotoDto(string Url);

    private sealed record GalleryRoomDto(Guid Id, string Title, List<GalleryPhotoDto> Photos);

    private sealed record GalleryDesignDto(Guid Id, string Name, List<GalleryRoomDto> Rooms);
}
