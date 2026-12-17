using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace DesignApp.IntegrationTests;

/// <summary>
/// The built-in library over HTTP: the designs are listed with their layouts' photos.
/// </summary>
/// <param name="factory">The API running against test containers.</param>
public class LibraryApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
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
    public async Task The_old_copy_and_plan_routes_are_gone()
    {
        using var browser = factory.CreateClient();
        var design = await FirstDesignAsync(browser);
        var room = design.Rooms[0];

        Assert.Equal(HttpStatusCode.NotFound, (await browser.PostAsync($"/api/library/{design.Id}/{room.Id}/{room.Layouts[0].Id}/copy", null)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await browser.PostAsync($"/api/library/{design.Id}/copy", null)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await browser.PostAsync($"/api/library/{design.Id}/{room.Id}/{room.Layouts[0].Id}/plan", null)).StatusCode);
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
