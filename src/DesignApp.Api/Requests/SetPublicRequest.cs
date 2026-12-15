namespace DesignApp.Api.Requests;

/// <summary>Body of <c>PUT /api/designs/{id}/public</c> and <c>PUT /api/rooms/{id}/public</c>.</summary>
/// <param name="IsPublic">Whether everyone may see it in the gallery.</param>
internal sealed record SetPublicRequest(bool IsPublic);
