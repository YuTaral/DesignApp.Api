using DesignApp.Domain.Exceptions;
using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.Domain.Entities;

/// <summary>
/// A product a user marked on a photo and shared: its cropped image, name, category, size, color and notes. Everyone can
/// choose it for their built rooms; only its owner can remove it.
/// </summary>
public sealed class UploadedProduct
{
    /// <summary>The product's id (a time-ordered UUID v7).</summary>
    public Guid Id { get; private set; }

    /// <summary>Who uploaded it.</summary>
    public string OwnerId { get; private set; } = "";

    /// <summary>Its name, such as "oak side table".</summary>
    public string Name { get; private set; } = "";

    /// <summary>What kind of thing it is.</summary>
    public ProductCategory Category { get; private set; }

    /// <summary>How it is drawn in 3D: a block or a round shape on the floor, or a block on a wall.</summary>
    public ItemShape Shape { get; private set; }

    /// <summary>Its width, in centimetres.</summary>
    public double Width { get; private set; }

    /// <summary>Its depth, in centimetres.</summary>
    public double Depth { get; private set; }

    /// <summary>Its height, in centimetres.</summary>
    public double Height { get; private set; }

    /// <summary>Its color.</summary>
    public HexColor Color { get; private set; }

    /// <summary>What it is made of, such as "oak"; empty when not said.</summary>
    public string Material { get; private set; } = "";

    /// <summary>The owner's notes about it; empty when none.</summary>
    public string Notes { get; private set; } = "";

    /// <summary>Storage key of its cropped image (a JPEG).</summary>
    public string ImageKey { get; private set; } = "";

    /// <summary>Storage key of the photo it was marked on (a JPEG); empty for products shared before photos were kept.</summary>
    public string SourceKey { get; private set; } = "";

    /// <summary>The marked part's left edge in the source photo, as a share of its width.</summary>
    public double SelectionX { get; private set; }

    /// <summary>The marked part's top edge in the source photo, as a share of its height.</summary>
    public double SelectionY { get; private set; }

    /// <summary>The marked part's width in the source photo, as a share of its width.</summary>
    public double SelectionWidth { get; private set; } = 1;

    /// <summary>The marked part's height in the source photo, as a share of its height.</summary>
    public double SelectionHeight { get; private set; } = 1;

    /// <summary>When it was uploaded.</summary>
    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>When it was last changed: its images are cached by this, so a new crop shows at once.</summary>
    public DateTimeOffset UpdatedAt { get; private set; }

    /// <summary>The marked part of the source photo.</summary>
    public ProductSelection Selection => new(SelectionX, SelectionY, SelectionWidth, SelectionHeight);

    private UploadedProduct() { } // for EF Core

    /// <summary>A new product.</summary>
    /// <param name="id">Chosen by the caller, so the image can be stored under it first.</param>
    /// <param name="ownerId">Who uploads it.</param>
    /// <param name="name">Its name.</param>
    /// <param name="category">What kind of thing it is.</param>
    /// <param name="shape">How it is drawn: <see cref="ItemShape.Box"/>, <see cref="ItemShape.Cylinder"/> or <see cref="ItemShape.WallBox"/>.</param>
    /// <param name="width">Its width, in centimetres.</param>
    /// <param name="depth">Its depth, in centimetres.</param>
    /// <param name="height">Its height, in centimetres.</param>
    /// <param name="color">Its color.</param>
    /// <param name="material">What it is made of; may be empty.</param>
    /// <param name="notes">The owner's notes; may be empty.</param>
    /// <param name="imageKey">Storage key of its image.</param>
    /// <param name="sourceKey">Storage key of the photo it was marked on.</param>
    /// <param name="selection">The part of that photo it was marked in.</param>
    /// <param name="now">When it is uploaded.</param>
    /// <exception cref="DomainException">A field is missing or outside its limits.</exception>
    public static UploadedProduct Create(Guid id, string ownerId, string name, ProductCategory category, ItemShape shape, double width, double depth, double height,
        HexColor color, string? material, string? notes, string imageKey, string sourceKey, ProductSelection selection, DateTimeOffset now)
    {
        if (id == Guid.Empty || string.IsNullOrWhiteSpace(ownerId) || string.IsNullOrWhiteSpace(imageKey) || string.IsNullOrWhiteSpace(sourceKey) || selection is null)
        {
            throw new DomainException(Messages.ProductFields);
        }

        var (named, made, noted) = Check(name, category, shape, width, depth, height, material, notes);

        return new UploadedProduct
        {
            Id = id, OwnerId = ownerId, Name = named, Category = category, Shape = shape, Width = width, Depth = depth, Height = height, Color = color,
            Material = made, Notes = noted, ImageKey = imageKey, SourceKey = sourceKey, SelectionX = selection.X, SelectionY = selection.Y,
            SelectionWidth = selection.Width, SelectionHeight = selection.Height, CreatedAt = now, UpdatedAt = now,
        };
    }

    /// <summary>Changes what the owner says about the product, and the part of the photo it was marked in.</summary>
    /// <param name="name">Its name.</param>
    /// <param name="category">What kind of thing it is.</param>
    /// <param name="shape">How it is drawn.</param>
    /// <param name="width">Its width, in centimetres.</param>
    /// <param name="depth">Its depth, in centimetres.</param>
    /// <param name="height">Its height, in centimetres.</param>
    /// <param name="color">Its color.</param>
    /// <param name="material">What it is made of; may be empty.</param>
    /// <param name="notes">The owner's notes; may be empty.</param>
    /// <param name="selection">The part of the source photo it was marked in.</param>
    /// <param name="now">When it is changed.</param>
    /// <exception cref="DomainException">A field is missing or outside its limits.</exception>
    public void Edit(string name, ProductCategory category, ItemShape shape, double width, double depth, double height, HexColor color, string? material, string? notes,
        ProductSelection selection, DateTimeOffset now)
    {
        var (named, made, noted) = Check(name, category, shape, width, depth, height, material, notes);

        ArgumentNullException.ThrowIfNull(selection);
        (Name, Category, Shape, Width, Depth, Height, Color, Material, Notes) = (named, category, shape, width, depth, height, color, made, noted);
        (SelectionX, SelectionY, SelectionWidth, SelectionHeight, UpdatedAt) = (selection.X, selection.Y, selection.Width, selection.Height, now);
    }

    /// <summary>Says where the photo the product was marked on is kept (a product shared before photos were kept gets one when it is edited).</summary>
    /// <param name="sourceKey">Storage key of the photo.</param>
    public void KeepSource(string sourceKey)
    {
        SourceKey = sourceKey;
    }

    /// <summary>Checks the fields a user can say, and trims their texts.</summary>
    private static (string Name, string Material, string Notes) Check(string? name, ProductCategory category, ItemShape shape, double width, double depth, double height,
        string? material, string? notes)
    {
        var named = (name ?? "").Trim();
        var made = (material ?? "").Trim();
        var noted = (notes ?? "").Trim();

        if (named.Length is 0 or > Products.MaxNameLength
            || !Enum.IsDefined(category))
        {
            throw new DomainException(Messages.ProductFields);
        }

        if (made.Length > Products.MaxMaterialLength || noted.Length > Products.MaxNotesLength)
        {
            throw new DomainException(Messages.ProductText);
        }

        if (shape is not (ItemShape.Box or ItemShape.Cylinder or ItemShape.WallBox))
        {
            throw new DomainException(Messages.ProductShape);
        }

        if (!double.IsFinite(width) || !double.IsFinite(depth) || !double.IsFinite(height)
            || new[] { width, depth, height }.Any(side => side < Products.MinSize || side > Products.MaxSize))
        {
            throw new DomainException(Messages.ProductSize);
        }

        return (named, made, noted);
    }
}
