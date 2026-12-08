namespace DesignApp.Infrastructure.Identity;

/// <summary>The part of Google's answer about an access token that the app reads.</summary>
/// <param name="Aud">The client id of the app the token was made for.</param>
internal sealed record GoogleToken(string? Aud);
