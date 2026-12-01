using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.Application.Objects;

/// <summary>
/// The finish a room photo shows, as the AI read it: the ceiling's and trim's colors, the architecture, the fittings,
/// the floor's material, the paint's sheen and the light. The colors and the floor material may be unusable; the
/// reader (<see cref="Helpers.PhotoPlanReader"/>) keeps the default for those.
/// </summary>
/// <param name="CeilingColor">The ceiling's color, #RRGGBB.</param>
/// <param name="TrimColor">The trim's color (skirting, casings, mouldings), #RRGGBB.</param>
/// <param name="Ceiling">How the ceiling is shaped.</param>
/// <param name="BeamColor">The exposed beams' color, #RRGGBB.</param>
/// <param name="Mouldings">The mouldings along the walls.</param>
/// <param name="Wainscot">The panelling on the lower part of the walls.</param>
/// <param name="Casing">The trim around the doors and windows.</param>
/// <param name="FloorMaterial">What the floor is made of within its type; empty for any.</param>
/// <param name="WallSheen">How shiny the painted walls are.</param>
/// <param name="Tone">The color of the lamps' light.</param>
/// <param name="TimeOfDay">When the photo looks taken.</param>
/// <param name="Fittings">The kitchen's and bathroom's fittings.</param>
public sealed record PhotoPlanFinish(string CeilingColor, string TrimColor, CeilingStyle Ceiling, string BeamColor, IReadOnlyList<Moulding> Mouldings, Wainscot Wainscot,
    Casing Casing, string FloorMaterial, PaintSheen WallSheen, LightTone Tone, TimeOfDay TimeOfDay, RoomFittings Fittings);
