using static DesignApp.Domain.Constants;

namespace DesignApp.Api.Requests;

/// <summary>The body of <c>POST /api/rooms/{id}/redesign</c>.</summary>
/// <param name="TakeId">The photo to start from; missing for the photo as uploaded.</param>
/// <param name="RoomType">What kind of room the photo shows.</param>
/// <param name="Areas">The only parts that may change; missing or empty for no limit.</param>
/// <param name="Style">The interior style, if any.</param>
/// <param name="Palette">Four comma-separated colors, if any.</param>
/// <param name="Instructions">The user's own words, if any.</param>
/// <param name="Note">How the new photo is described in the room's photos.</param>
public sealed record RedesignRequest(Guid? TakeId, RoomType? RoomType, IReadOnlyList<RedesignArea>? Areas, PhotoStyle? Style,
    string? Palette, string? Instructions, string? Note);
