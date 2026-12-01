using DesignApp.Domain.Objects;

namespace DesignApp.Application.Objects;

/// <summary>One layout of a library room: a photo of it, which the room's AI can read into a plan.</summary>
/// <param name="Id">The layout's id inside its room, such as <c>2</c>.</param>
/// <param name="Width">Width of the photo, in pixels.</param>
/// <param name="Height">Height of the photo, in pixels.</param>
public sealed record LibraryLayout(string Id, int Width, int Height);
