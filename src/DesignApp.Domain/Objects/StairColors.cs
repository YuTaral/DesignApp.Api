namespace DesignApp.Domain.Objects;

/// <summary>
/// The colors of a staircase's parts besides its own <see cref="PlanItem.Color"/>, which is its structure (the arch
/// under the steps, the post and the handrail): the top of each step and the riser, the upright face between steps.
/// </summary>
/// <param name="Step">The color of the top of each step.</param>
/// <param name="Riser">The color of the riser.</param>
public sealed record StairColors(HexColor Step, HexColor Riser);
