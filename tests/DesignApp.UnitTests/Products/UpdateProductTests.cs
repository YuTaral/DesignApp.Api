using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Application.UseCases;
using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.UnitTests.Products;

/// <summary>Changing a shared product, with fakes in place of the database, storage and photo processor.</summary>
public class UpdateProductTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 9, 9, 0, 0, TimeSpan.Zero);

    private readonly FakeStorage _storage = new();
    private readonly FakeProducts _products = new();

    private static NewProduct Lamp(string name = "Reading lamp", double width = 30)
    {
        return new(name, ProductCategory.Lighting, ItemShape.Cylinder, width, 30, 120, HexColor.Parse("#222222"), "brass", "from the shop", new ProductSelection(0.1, 0.1, 0.3, 0.6));
    }

    private async Task<DesignApp.Domain.Entities.UploadedProduct> SharedAsync(string owner = "user-1")
    {
        var upload = new UploadProduct(new AcceptingImages(), _storage, _products, new FixedUser(owner), new FixedClock(Now));
        var result = await upload.HandleAsync(new MemoryStream([1]), new MemoryStream([2]), Lamp(), CancellationToken.None);

        return result.Value;
    }

    private UpdateProduct Handler(string owner = "user-1")
    {
        return new(new AcceptingImages(), _storage, _products, new FixedUser(owner), new FixedClock(Now.AddHours(1)));
    }

    [Fact]
    public async Task The_owner_changes_the_details_and_the_selection_without_sending_images()
    {
        var product = await SharedAsync();
        var before = _storage.Files.Count;

        var result = await Handler().HandleAsync(product.Id, null, null, Lamp("Floor lamp", 35), CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Equal(("Floor lamp", 35.0, Now.AddHours(1)), (product.Name, product.Width, product.UpdatedAt));
        Assert.Equal(before, _storage.Files.Count);
    }

    [Fact]
    public async Task A_new_crop_replaces_the_stored_image()
    {
        var product = await SharedAsync();

        var result = await Handler().HandleAsync(product.Id, new MemoryStream([9]), null, Lamp(), CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Equal([0xFF, 0xD8], _storage.Files[product.ImageKey].Content);
    }

    [Fact]
    public async Task Another_user_cannot_change_the_product()
    {
        var product = await SharedAsync();

        var result = await Handler("user-2").HandleAsync(product.Id, null, null, Lamp("Mine now"), CancellationToken.None);

        Assert.Equal(DesignApp.Domain.Constants.Messages.ProductMissing, result.Error);
        Assert.Equal("Reading lamp", product.Name);
    }

    [Fact]
    public async Task Invalid_details_are_refused_and_leave_the_product_as_it_was()
    {
        var product = await SharedAsync();

        var result = await Handler().HandleAsync(product.Id, null, null, Lamp(width: 1), CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Equal(30.0, product.Width);
    }

    /// <summary>A photo processor that accepts everything.</summary>
    private sealed class AcceptingImages : IPhotoProcessor
    {
        public Result<ProcessedPhoto> Process(Stream upload, int minShortEdge)
        {
            return new ProcessedPhoto([0xFF, 0xD8], 200, 100);
        }
    }
}
