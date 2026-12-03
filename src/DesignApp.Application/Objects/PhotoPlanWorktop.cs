using static DesignApp.Domain.Constants;

namespace DesignApp.Application.Objects;

/// <summary>
/// The kitchen's worktop as a room photo shows it: what it is made of and its color, and what covers the wall behind it.
/// Every unit with a worktop gets it (an island without the backsplash).
/// </summary>
/// <param name="Material">What it is made of, one of <c>Constants.Builder.WorktopMaterials</c> (may be unknown).</param>
/// <param name="Color">Its color, #RRGGBB (may be invalid).</param>
/// <param name="Backsplash">What covers the wall behind it.</param>
/// <param name="BacksplashColor">The tiles' or glass's color, #RRGGBB (may be invalid).</param>
public sealed record PhotoPlanWorktop(string Material, string Color, BacksplashKind Backsplash, string BacksplashColor);
