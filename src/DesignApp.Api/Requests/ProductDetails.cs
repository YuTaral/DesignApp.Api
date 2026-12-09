using DesignApp.Application.Objects;
using DesignApp.Domain.Exceptions;
using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.Api.Requests;

/// <summary>What a user says about a product, as sent in multipart form fields (the images come as files).</summary>
/// <param name="Name">Its name.</param>
/// <param name="Category">What kind of thing it is.</param>
/// <param name="Shape">How it is drawn in 3D: <c>Box</c>, <c>Cylinder</c> or <c>WallBox</c>.</param>
/// <param name="Width">Its width, in centimetres.</param>
/// <param name="Depth">Its depth, in centimetres.</param>
/// <param name="Height">Its height, in centimetres.</param>
/// <param name="Color">Its color, as #RRGGBB.</param>
/// <param name="Material">What it is made of; optional.</param>
/// <param name="Notes">The user's notes; optional.</param>
/// <param name="SelectionX">The marked part's left edge in the source photo, from 0 to 1.</param>
/// <param name="SelectionY">The marked part's top edge in the source photo, from 0 to 1.</param>
/// <param name="SelectionWidth">The marked part's width in the source photo, from 0 to 1.</param>
/// <param name="SelectionHeight">The marked part's height in the source photo, from 0 to 1.</param>
public sealed record ProductDetails(string Name, string Category, string Shape, double Width, double Depth, double Height, string Color, string? Material, string? Notes,
    double SelectionX, double SelectionY, double SelectionWidth, double SelectionHeight)
{
    /// <summary>What the fields say about the product.</summary>
    /// <exception cref="DomainException">The category, shape, color or selection is not valid.</exception>
    public NewProduct ToProduct()
    {
        if (!Enum.TryParse<ProductCategory>(Category, ignoreCase: true, out var category))
        {
            throw new DomainException(Messages.ProductFields);
        }

        if (!Enum.TryParse<ItemShape>(Shape, ignoreCase: true, out var shape))
        {
            throw new DomainException(Messages.ProductShape);
        }

        return new(Name, category, shape, Width, Depth, Height, HexColor.Parse(Color ?? ""), Material, Notes,
            new ProductSelection(SelectionX, SelectionY, SelectionWidth, SelectionHeight));
    }
}
