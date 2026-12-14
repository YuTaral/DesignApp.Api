namespace DesignApp.Api.Requests;

/// <summary>Body of <c>POST /api/designs</c>.</summary>
/// <param name="RoomId">The design's first room; none for an empty design.</param>
/// <param name="Name">What to call the design (1 to 80 characters).</param>
/// <param name="Description">An optional short description (up to 300 characters).</param>
internal sealed record CreateDesignRequest(Guid? RoomId, string? Name, string? Description);
