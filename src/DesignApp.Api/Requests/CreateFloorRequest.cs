namespace DesignApp.Api.Requests;

/// <summary>Body of <c>POST /api/floors</c>.</summary>
/// <param name="Name">What to call the floor (1 to 80 characters).</param>
internal sealed record CreateFloorRequest(string? Name);
