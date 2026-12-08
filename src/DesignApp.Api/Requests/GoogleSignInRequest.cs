namespace DesignApp.Api.Requests;

/// <summary>Body of <c>POST /api/account/google</c>.</summary>
/// <param name="AccessToken">The token Google's sign-in window gave the browser.</param>
internal sealed record GoogleSignInRequest(string? AccessToken);
