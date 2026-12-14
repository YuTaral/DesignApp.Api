namespace DesignApp.Api.Requests;

/// <summary>Body of <c>POST /api/floors</c>.</summary>
/// <param name="DesignId">The design it is a floor of.</param>
/// <param name="Name">What to call the floor (1 to 80 characters).</param>
internal sealed record CreateFloorRequest(Guid DesignId, string? Name);
