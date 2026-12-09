using Microsoft.AspNetCore.Mvc;

namespace DesignApp.Api.Requests;

/// <summary>The form fields (not the files) of an upload or change of a product, bound one by one from the multipart form.</summary>
public sealed record ProductFields
{
    /// <summary>Its name.</summary>
    [FromForm(Name = "name")] public string Name { get; init; } = "";

    /// <summary>What kind of thing it is.</summary>
    [FromForm(Name = "category")] public string Category { get; init; } = "";

    /// <summary>How it is drawn in 3D.</summary>
    [FromForm(Name = "shape")] public string Shape { get; init; } = "";

    /// <summary>Its width, in centimetres.</summary>
    [FromForm(Name = "width")] public double Width { get; init; }

    /// <summary>Its depth, in centimetres.</summary>
    [FromForm(Name = "depth")] public double Depth { get; init; }

    /// <summary>Its height, in centimetres.</summary>
    [FromForm(Name = "height")] public double Height { get; init; }

    /// <summary>Its color, as #RRGGBB.</summary>
    [FromForm(Name = "color")] public string Color { get; init; } = "";

    /// <summary>What it is made of; optional.</summary>
    [FromForm(Name = "material")] public string? Material { get; init; }

    /// <summary>The user's notes; optional.</summary>
    [FromForm(Name = "notes")] public string? Notes { get; init; }

    /// <summary>The marked part's left edge, from 0 to 1.</summary>
    [FromForm(Name = "selectionX")] public double SelectionX { get; init; }

    /// <summary>The marked part's top edge, from 0 to 1.</summary>
    [FromForm(Name = "selectionY")] public double SelectionY { get; init; }

    /// <summary>The marked part's width, from 0 to 1.</summary>
    [FromForm(Name = "selectionWidth")] public double SelectionWidth { get; init; } = 1;

    /// <summary>The marked part's height, from 0 to 1.</summary>
    [FromForm(Name = "selectionHeight")] public double SelectionHeight { get; init; } = 1;

    /// <summary>The fields as the details of a product.</summary>
    public ProductDetails ToDetails()
    {
        return new(Name, Category, Shape, Width, Depth, Height, Color, Material, Notes, SelectionX, SelectionY, SelectionWidth, SelectionHeight);
    }
}
