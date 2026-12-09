using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.Application.Objects;

/// <summary>What a user says about one product they marked on a photo, to share it.</summary>
/// <param name="Name">Its name.</param>
/// <param name="Category">What kind of thing it is.</param>
/// <param name="Shape">How it is drawn in 3D.</param>
/// <param name="Width">Its width, in centimetres.</param>
/// <param name="Depth">Its depth, in centimetres.</param>
/// <param name="Height">Its height, in centimetres.</param>
/// <param name="Color">Its color.</param>
/// <param name="Material">What it is made of; may be empty.</param>
/// <param name="Notes">The user's notes; may be empty.</param>
/// <param name="Selection">The part of the source photo it was marked in.</param>
public sealed record NewProduct(string Name, ProductCategory Category, ItemShape Shape, double Width, double Depth, double Height, HexColor Color, string? Material, string? Notes, ProductSelection Selection);
