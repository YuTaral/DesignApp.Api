using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using DesignApp.Tests;

namespace DesignApp.IntegrationTests;

/// <summary>End-to-end tests of the <c>/api/products</c> endpoints: sharing a product, listing everyone's, and removing one's own.</summary>
/// <param name="factory">The API running against test containers.</param>
public class ProductApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Password = "correct horse battery";

    [Fact]
    public async Task A_signed_in_user_shares_a_product_and_everyone_sees_it_with_its_image()
    {
        using var owner = await SignedInAsync();
        using var visitor = factory.CreateClient();
        var name = $"Sideboard {Guid.NewGuid():N}";

        using var created = await ShareAsync(owner, name);

        Assert.True(created.StatusCode == HttpStatusCode.Created, await created.Content.ReadAsStringAsync());
        var product = await created.Content.ReadFromJsonAsync<ProductDto>();

        Assert.Equal((name, "Storage", "Box", 160.0, "#7A5230", true), (product!.Name, product.Category, product.Shape, product.Width, product.Color, product.Mine));
        Assert.StartsWith($"/api/products/{product.Id}/image?v=", product.ImageUrl);

        var seen = (await visitor.GetFromJsonAsync<List<ProductDto>>("/api/products"))!.Single(p => p.Id == product.Id);

        Assert.False(seen.Mine);
        using var image = await visitor.GetAsync(seen.ImageUrl);

        Assert.Equal(HttpStatusCode.OK, image.StatusCode);
        Assert.Equal(DesignApp.Application.Constants.ContentTypes.Jpeg, image.Content.Headers.ContentType?.MediaType);
        Assert.Contains("immutable", image.Headers.CacheControl?.ToString());
    }

    [Fact]
    public async Task Guests_cannot_share_products()
    {
        using var guest = factory.CreateClient();

        using var response = await ShareAsync(guest, "Chair");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(DesignApp.Application.Constants.Messages.ProductSignIn, problem.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task Only_the_owner_can_remove_a_product()
    {
        using var owner = await SignedInAsync();
        using var other = await SignedInAsync();
        var product = (await (await ShareAsync(owner, "Lamp")).Content.ReadFromJsonAsync<ProductDto>())!;

        using var refused = await other.DeleteAsync($"/api/products/{product.Id}");

        Assert.Equal(HttpStatusCode.NotFound, refused.StatusCode);

        using var removed = await owner.DeleteAsync($"/api/products/{product.Id}");

        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.DoesNotContain((await other.GetFromJsonAsync<List<ProductDto>>("/api/products"))!, p => p.Id == product.Id);
        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync(product.ImageUrl)).StatusCode);
    }

    [Fact]
    public async Task Bad_images_and_sizes_are_refused_with_a_readable_error()
    {
        using var owner = await SignedInAsync();

        using var notAPhoto = await ShareAsync(owner, "Chair", image: "hello"u8.ToArray());
        using var tooBig = await ShareAsync(owner, "Chair", width: "9999");

        Assert.Equal(HttpStatusCode.BadRequest, notAPhoto.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, tooBig.StatusCode);
        Assert.Equal(DesignApp.Api.Constants.Titles.ProductFailed, (await notAPhoto.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("title").GetString());
    }

    [Fact]
    public async Task The_owner_changes_a_product_and_its_source_photo_and_selection_come_back()
    {
        using var owner = await SignedInAsync();
        var product = (await (await ShareAsync(owner, "Stool")).Content.ReadFromJsonAsync<ProductDto>())!;

        Assert.Equal((0.25, 0.5), (product.SelectionX, product.SelectionWidth));
        using var source = await owner.GetAsync(product.SourceUrl);

        Assert.Equal(HttpStatusCode.OK, source.StatusCode);
        Assert.NotEqual(product.ImageUrl, product.SourceUrl);

        using var edited = await owner.PutAsync($"/api/products/{product.Id}", Form("Tall stool", "300"));

        Assert.Equal(HttpStatusCode.OK, edited.StatusCode);
        var changed = (await edited.Content.ReadFromJsonAsync<ProductDto>())!;

        Assert.Equal(("Tall stool", 300.0), (changed.Name, changed.Width));
        Assert.NotEqual(product.ImageUrl, changed.ImageUrl);
    }

    [Fact]
    public async Task The_list_can_be_cut_to_a_category_some_ids_and_a_page()
    {
        using var owner = await SignedInAsync();
        var shelf = (await (await ShareAsync(owner, "Shelf")).Content.ReadFromJsonAsync<ProductDto>())!;

        var storage = await owner.GetFromJsonAsync<List<ProductDto>>("/api/products?category=Storage");
        var plants = await owner.GetFromJsonAsync<List<ProductDto>>("/api/products?category=Plants");
        var byId = await owner.GetFromJsonAsync<List<ProductDto>>($"/api/products?ids={shelf.Id}");
        var paged = await owner.GetFromJsonAsync<List<ProductDto>>("/api/products?category=Storage&skip=1000&take=5");
        using var unknown = await owner.GetAsync("/api/products?category=Spaceships");

        Assert.Contains(storage!, p => p.Id == shelf.Id);
        Assert.DoesNotContain(plants!, p => p.Id == shelf.Id);
        Assert.Equal(shelf.Id, Assert.Single(byId!).Id);
        Assert.Empty(paged!);
        Assert.Equal(HttpStatusCode.BadRequest, unknown.StatusCode);
    }

    [Fact]
    public async Task Only_the_owner_can_change_a_product()
    {
        using var owner = await SignedInAsync();
        using var other = await SignedInAsync();
        var product = (await (await ShareAsync(owner, "Shelf")).Content.ReadFromJsonAsync<ProductDto>())!;

        using var refused = await other.PutAsync($"/api/products/{product.Id}", Form("Mine now", "100"));

        Assert.Equal(HttpStatusCode.NotFound, refused.StatusCode);
    }

    [Fact]
    public async Task The_plans_ai_suggests_the_details_from_a_photo_for_signed_in_users_only()
    {
        using var owner = await SignedInAsync();
        using var plan = await owner.PostAsJsonAsync("/api/plans", new { name = "Lounge", roomType = "LivingRoom", width = 4.0, length = 5.0, height = 2.6, wallColor = "#E8E2D6", floorColor = "#B89B7A" });
        var planId = (await plan.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();

        using var suggested = await owner.PostAsync("/api/products/suggest", Suggest(planId));
        var suggestion = await suggested.Content.ReadFromJsonAsync<JsonElement>();
        using var elsewhere = await owner.PostAsync("/api/products/suggest", Suggest(Guid.NewGuid()));
        using var guest = factory.CreateClient();
        using var refused = await guest.PostAsync("/api/products/suggest", Suggest(planId));

        Assert.Equal(HttpStatusCode.OK, suggested.StatusCode);
        Assert.Equal(("Walnut sideboard", "Storage", "Box"), (suggestion.GetProperty("name").GetString(), suggestion.GetProperty("category").GetString(), suggestion.GetProperty("shape").GetString()));
        Assert.Matches("^#[0-9A-F]{6}$", suggestion.GetProperty("color").GetString()!);
        Assert.Equal(HttpStatusCode.NotFound, elsewhere.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, refused.StatusCode);
    }

    /// <summary>A request for suggestions: a cropped photo and the plan.</summary>
    private static MultipartFormDataContent Suggest(Guid planId)
    {
        return new MultipartFormDataContent { { new ByteArrayContent(TestImages.Create(300, 200)), "image", "product.jpg" }, { new StringContent(planId.ToString()), "planId" } };
    }

    /// <summary>The details of a product as form fields, without the images.</summary>
    private static MultipartFormDataContent Form(string name, string width)
    {
        return new MultipartFormDataContent
        {
            { new StringContent(name), "name" }, { new StringContent("Storage"), "category" }, { new StringContent("Box"), "shape" }, { new StringContent(width), "width" },
            { new StringContent("45"), "depth" }, { new StringContent("80"), "height" }, { new StringContent("#7A5230"), "color" }, { new StringContent("0.1"), "selectionX" },
            { new StringContent("0.1"), "selectionY" }, { new StringContent("0.4"), "selectionWidth" }, { new StringContent("0.4"), "selectionHeight" },
        };
    }

    /// <summary>A browser signed in to a fresh account.</summary>
    private async Task<HttpClient> SignedInAsync()
    {
        var browser = factory.CreateClient();

        (await browser.PostAsJsonAsync("/api/account/sign-up", new { email = $"user-{Guid.NewGuid():N}@example.com", password = Password })).EnsureSuccessStatusCode();

        return browser;
    }

    /// <summary>Shares a product as the browser.</summary>
    private static async Task<HttpResponseMessage> ShareAsync(HttpClient browser, string name, byte[]? image = null, string width = "160")
    {
        using var content = new ByteArrayContent(image ?? TestImages.Create(300, 200));

        content.Headers.ContentType = new MediaTypeHeaderValue(DesignApp.Application.Constants.ContentTypes.Jpeg);
        using var form = new MultipartFormDataContent
        {
            { content, "image", "product.jpg" }, { new ByteArrayContent(TestImages.Create(800, 600)), "source", "photo.jpg" }, { new StringContent("0.25"), "selectionX" }, { new StringContent("0.1"), "selectionY" },
            { new StringContent("0.5"), "selectionWidth" }, { new StringContent("0.6"), "selectionHeight" }, { new StringContent(name), "name" }, { new StringContent("Storage"), "category" }, { new StringContent("Box"), "shape" },
            { new StringContent(width), "width" }, { new StringContent("45"), "depth" }, { new StringContent("80"), "height" }, { new StringContent("#7A5230"), "color" },
        };

        return await browser.PostAsync("/api/products", form);
    }

    private sealed record ProductDto(Guid Id, string Name, string Category, string Shape, double Width, string Color, string ImageUrl, string SourceUrl, double SelectionX, double SelectionWidth, bool Mine);
}
