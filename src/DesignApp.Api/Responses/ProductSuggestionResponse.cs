using DesignApp.Application.Objects;

namespace DesignApp.Api.Responses;

/// <summary>What the AI read from a product's photo, to fill the upload form with.</summary>
/// <param name="Name">A short name.</param>
/// <param name="Category">What kind of thing it is.</param>
/// <param name="Shape">How it is drawn: Box, Cylinder or WallBox.</param>
/// <param name="Width">Its width, in centimetres.</param>
/// <param name="Depth">Its depth, in centimetres.</param>
/// <param name="Height">Its height, in centimetres.</param>
/// <param name="Color">Its main color, as #RRGGBB.</param>
/// <param name="Material">What it looks made of; may be empty.</param>
public sealed record ProductSuggestionResponse(string Name, string Category, string Shape, double Width, double Depth, double Height, string Color, string Material)
{
    /// <summary>Maps a suggestion to its API shape.</summary>
    /// <param name="suggestion">The suggestion.</param>
    public static ProductSuggestionResponse From(ProductSuggestion suggestion)
    {
        ArgumentNullException.ThrowIfNull(suggestion);

        return new(suggestion.Name, suggestion.Category.ToString(), suggestion.Shape.ToString(), suggestion.Width, suggestion.Depth, suggestion.Height, suggestion.Color.Value, suggestion.Material);
    }
}
