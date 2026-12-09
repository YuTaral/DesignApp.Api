using DesignApp.Domain.Entities;

using static DesignApp.Domain.Constants;

namespace DesignApp.Api.Responses;

/// <summary>A product a user shared.</summary>
/// <param name="Id">The product's id.</param>
/// <param name="Name">Its name.</param>
/// <param name="Category">What kind of thing it is.</param>
/// <param name="Shape">How it is drawn in 3D.</param>
/// <param name="Width">Its width, in centimetres.</param>
/// <param name="Depth">Its depth, in centimetres.</param>
/// <param name="Height">Its height, in centimetres.</param>
/// <param name="Color">Its color, as #RRGGBB.</param>
/// <param name="Material">What it is made of; empty when not said.</param>
/// <param name="Notes">The owner's notes; empty when none.</param>
/// <param name="ImageUrl">Where its cropped image is (the address changes when the crop does).</param>
/// <param name="SourceUrl">Where the photo it was marked on is; the cropped image itself for a product shared before photos were kept.</param>
/// <param name="SelectionX">The marked part's left edge in that photo, from 0 to 1.</param>
/// <param name="SelectionY">The marked part's top edge in that photo, from 0 to 1.</param>
/// <param name="SelectionWidth">The marked part's width in that photo, from 0 to 1.</param>
/// <param name="SelectionHeight">The marked part's height in that photo, from 0 to 1.</param>
/// <param name="Mine">Whether the requesting user shared it (and may remove it).</param>
/// <param name="CreatedAt">When it was shared.</param>
public sealed record UploadedProductResponse(Guid Id, string Name, ProductCategory Category, ItemShape Shape, double Width, double Depth, double Height, string Color,
    string Material, string Notes, string ImageUrl, string SourceUrl, double SelectionX, double SelectionY, double SelectionWidth, double SelectionHeight, bool Mine, DateTimeOffset CreatedAt)
{
    /// <summary>A product as the API returns it.</summary>
    /// <param name="product">The product.</param>
    /// <param name="userId">The requesting user, to say whether the product is theirs.</param>
    public static UploadedProductResponse From(UploadedProduct product, string userId)
    {
        ArgumentNullException.ThrowIfNull(product);

        return new(product.Id, product.Name, product.Category, product.Shape, product.Width, product.Depth, product.Height, product.Color.Value, product.Material, product.Notes,
            Constants.Routes.ProductImageUrl(product.Id, product.UpdatedAt), Constants.Routes.ProductSourceUrl(product.Id, product.UpdatedAt, product.SourceKey.Length > 0),
            product.SelectionX, product.SelectionY, product.SelectionWidth, product.SelectionHeight, product.OwnerId == userId, product.CreatedAt);
    }
}
