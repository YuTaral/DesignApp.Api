namespace DesignApp.Api.Requests;

/// <summary>Body of <c>PUT /api/rooms/{id}/takes/{takeId}/note</c>.</summary>
/// <param name="Note">The photo's description; empty clears it.</param>
internal sealed record DescribeTakeRequest(string Note);
