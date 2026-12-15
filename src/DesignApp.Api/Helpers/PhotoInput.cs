using DesignApp.Application.Objects;
using DesignApp.Domain.Objects;
using static DesignApp.Domain.Constants;

namespace DesignApp.Api.Helpers;

/// <summary>What <see cref="PhotoFormReader"/> read from the fields every photo request shares.</summary>
/// <param name="Ai">The AI chosen for the photo, or <c>null</c> for the plan's own.</param>
/// <param name="Style">The interior style.</param>
/// <param name="Look">The look.</param>
/// <param name="Palette">The furniture colors, if sent.</param>
/// <param name="Layout">Each object's box in the 3D view, if sent.</param>
/// <param name="InReference">Each object's box in the run's first photo, if sent.</param>
internal sealed record PhotoInput(AiMode? Ai, PhotoStyle Style, PhotoLook Look, PhotoPalette? Palette, List<ItemBox>? Layout, List<ItemBox>? InReference);
