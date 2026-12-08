namespace DesignApp.Api.Responses;

/// <summary>The ways to sign in this server offers besides email and password.</summary>
/// <param name="GoogleClientId">The client id for Google sign-in, or <c>null</c> when Google sign-in is off.</param>
internal sealed record AccountOptionsResponse(string? GoogleClientId);
