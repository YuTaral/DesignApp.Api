using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Application.UseCases;
using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.UnitTests.Products;

/// <summary>Sharing a product from a photo, with fakes in place of the database, storage and photo processor.</summary>
public class UploadProductTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 9, 9, 0, 0, TimeSpan.Zero);

    private readonly FakeStorage _storage = new();
    private readonly FakeProducts _products = new();
    private readonly CroppedImages _images = new();

    private static NewProduct Sideboard(double width = 160)
    {
        return new("  Walnut sideboard ", ProductCategory.Storage, ItemShape.Box, width, 45, 80, HexColor.Parse("#7A5230"), " Walnut ", null, new ProductSelection(0.2, 0.3, 0.4, 0.5));
    }

    private UploadProduct Handler(string userId = "user-1", bool signedIn = true)
    {
        return new(_images, _storage, _products, new FixedUser(userId, signedIn), new FixedClock(Now));
    }

    [Fact]
    public async Task Stores_the_image_and_saves_the_trimmed_product_for_its_owner()
    {
        var result = await Handler().HandleAsync(new MemoryStream([1]), new MemoryStream([2]), Sideboard(), CancellationToken.None);

        var product = result.Value;

        Assert.Equal(("Walnut sideboard", "Walnut", "", "user-1", Now), (product.Name, product.Material, product.Notes, product.OwnerId, product.CreatedAt));
        Assert.Equal(DesignApp.Application.Constants.Products.ImageKey(product.Id), product.ImageKey);
        Assert.Equal(DesignApp.Application.Constants.ContentTypes.Jpeg, _storage.Files[product.ImageKey].ContentType);
        Assert.Same(product, Assert.Single(_products.Saved));
        Assert.Equal(DesignApp.Application.Constants.Products.SourceKey(product.Id), product.SourceKey);
        Assert.Equal(new ProductSelection(0.2, 0.3, 0.4, 0.5), product.Selection);
        Assert.True(_storage.Files.ContainsKey(product.SourceKey));
    }

    [Theory]
    [InlineData(-0.1, 0, 0.5, 0.5)]
    [InlineData(0.6, 0, 0.5, 0.5)]
    [InlineData(0, 0, 0, 0.5)]
    public void A_selection_outside_the_photo_is_refused(double x, double y, double width, double height)
    {
        Assert.Throws<DesignApp.Domain.Exceptions.DomainException>(() => new ProductSelection(x, y, width, height));
    }

    [Fact]
    public async Task Guests_are_asked_to_sign_in()
    {
        var result = await Handler(signedIn: false).HandleAsync(new MemoryStream([1]), new MemoryStream([2]), Sideboard(), CancellationToken.None);

        Assert.Equal(DesignApp.Application.Constants.Messages.ProductSignIn, result.Error);
        Assert.Empty(_storage.Files);
        Assert.Empty(_products.Saved);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(401)]
    public async Task Sizes_outside_the_limits_are_refused_without_storing_anything(double width)
    {
        var result = await Handler().HandleAsync(new MemoryStream([1]), new MemoryStream([2]), Sideboard(width), CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Empty(_storage.Files);
        Assert.Empty(_products.Saved);
    }

    [Fact]
    public async Task An_image_that_is_not_a_photo_is_refused_with_the_processors_message()
    {
        _images.Refusal = "Not a photo";

        var result = await Handler().HandleAsync(new MemoryStream([1]), new MemoryStream([2]), Sideboard(), CancellationToken.None);

        Assert.Equal("Not a photo", result.Error);
        Assert.Empty(_products.Saved);
    }

    [Fact]
    public async Task One_user_can_share_only_so_many_products()
    {
        for (var i = 0; i < DesignApp.Domain.Constants.Products.MaxPerOwner; i++)
        {
            _ = (await Handler().HandleAsync(new MemoryStream([1]), new MemoryStream([2]), Sideboard(), CancellationToken.None)).Value;
        }

        var over = await Handler().HandleAsync(new MemoryStream([1]), new MemoryStream([2]), Sideboard(), CancellationToken.None);
        var other = await Handler("user-2").HandleAsync(new MemoryStream([1]), new MemoryStream([2]), Sideboard(), CancellationToken.None);

        Assert.Equal(DesignApp.Application.Constants.Messages.ProductLimit, over.Error);
        Assert.True(other.Succeeded);
    }

    [Fact]
    public async Task A_failed_save_removes_the_stored_image_again()
    {
        _products.FailOnSave = true;

        await Assert.ThrowsAsync<InvalidOperationException>(() => Handler().HandleAsync(new MemoryStream([1]), new MemoryStream([2]), Sideboard(), CancellationToken.None));

        Assert.Empty(_storage.Files);
    }

    /// <summary>A photo processor that accepts everything, or refuses with a message.</summary>
    private sealed class CroppedImages : IPhotoProcessor
    {
        /// <summary>When set, every file is refused with this message.</summary>
        public string? Refusal { get; set; }

        public Result<ProcessedPhoto> Process(Stream upload, int minShortEdge)
        {
            return Refusal is null ? new ProcessedPhoto([0xFF, 0xD8], 200, 100) : Result.Failure<ProcessedPhoto>(Refusal);
        }
    }
}
