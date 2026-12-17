using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.Application.Objects;

/// <summary>What the user chose for a redesign of a room photo.</summary>
/// <param name="RoomType">What kind of room the photo shows.</param>
/// <param name="Areas">The only parts that may change; empty for no such limit.</param>
/// <param name="Style">The interior style, if one was picked.</param>
/// <param name="Palette">The colors, if a palette was picked.</param>
/// <param name="Words">The user's own words, trimmed; empty for none.</param>
public sealed record RedesignChoices(RoomType RoomType, IReadOnlyList<RedesignArea> Areas, PhotoStyle? Style, PhotoPalette? Palette, string Words);
