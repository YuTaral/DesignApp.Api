using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.Application.Objects;

/// <summary>How a room's 360-degree photo is made, and where it goes.</summary>
/// <param name="Replaces">An older room of the plan the new room replaces; <c>null</c> to add one. Unused with <paramref name="RoomId"/>.</param>
/// <param name="Look">Exact, or Realistic (see <see cref="PhotoLook"/>).</param>
/// <param name="RoomId">
/// The room of a run's views (a Realistic run makes them first), which the 360-degree photo goes into, every object
/// copying its look from the room's first photo so it shows the same furniture, materials and decorations; <c>null</c>
/// to make a new room.
/// </param>
/// <param name="ReferenceBoxes">Where each object is in that first photo, to copy it from there; <c>null</c> for none.</param>
/// <param name="Ai">The AI that makes the photo and that the new room keeps; <c>null</c> for the plan's own.</param>
/// <param name="Palette">Optional furniture colors for this run only.</param>
public sealed record PanoramaRun(Guid? Replaces, PhotoLook Look = PhotoLook.Exact, Guid? RoomId = null, IReadOnlyList<ItemBox>? ReferenceBoxes = null, AiMode? Ai = null, PhotoPalette? Palette = null);
