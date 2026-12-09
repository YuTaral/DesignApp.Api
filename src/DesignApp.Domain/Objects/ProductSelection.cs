using DesignApp.Domain.Exceptions;

namespace DesignApp.Domain.Objects;

/// <summary>The part of a product's source photo the user marked, as shares of the photo's width and height (0 to 1 from its top-left corner).</summary>
public sealed record ProductSelection
{
    /// <summary>The marked part's left edge, as a share of the photo's width.</summary>
    public double X { get; }

    /// <summary>The marked part's top edge, as a share of the photo's height.</summary>
    public double Y { get; }

    /// <summary>The marked part's width, as a share of the photo's width.</summary>
    public double Width { get; }

    /// <summary>The marked part's height, as a share of the photo's height.</summary>
    public double Height { get; }

    /// <summary>The whole photo.</summary>
    public static ProductSelection Whole { get; } = new(0, 0, 1, 1);

    /// <summary>Marks a part of a photo.</summary>
    /// <param name="x">The left edge, from 0 to 1.</param>
    /// <param name="y">The top edge, from 0 to 1.</param>
    /// <param name="width">The width, above 0 and reaching no further than the photo's right edge.</param>
    /// <param name="height">The height, above 0 and reaching no further than the photo's bottom edge.</param>
    /// <exception cref="DomainException">The part doesn't lie inside the photo.</exception>
    public ProductSelection(double x, double y, double width, double height)
    {
        const double tolerance = 1e-6;

        if (!new[] { x, y, width, height }.All(double.IsFinite) || x < 0 || y < 0 || width <= 0 || height <= 0 || x + width > 1 + tolerance || y + height > 1 + tolerance)
        {
            throw new DomainException(Constants.Messages.ProductSelection);
        }

        (X, Y, Width, Height) = (x, y, width, height);
    }
}
