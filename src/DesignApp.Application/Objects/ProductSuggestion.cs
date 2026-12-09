using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.Application.Objects;

/// <summary>What the AI reads from a product's photo, to fill the upload form with: the user checks and changes it.</summary>
/// <param name="Name">A short name.</param>
/// <param name="Category">What kind of thing it is.</param>
/// <param name="Shape">How it is drawn: Box, Cylinder or WallBox.</param>
/// <param name="Width">Its width, in centimetres.</param>
/// <param name="Depth">Its depth, in centimetres.</param>
/// <param name="Height">Its height, in centimetres.</param>
/// <param name="Color">Its main color.</param>
/// <param name="Material">What it looks made of; may be empty.</param>
public sealed record ProductSuggestion(string Name, ProductCategory Category, ItemShape Shape, double Width, double Depth, double Height, HexColor Color, string Material);
