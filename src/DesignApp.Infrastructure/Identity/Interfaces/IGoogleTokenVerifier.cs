namespace DesignApp.Infrastructure.Identity;

/// <summary>Checks the token Google's sign-in window hands the browser.</summary>
public interface IGoogleTokenVerifier
{
    /// <summary>
    /// The person the token is for, or <c>null</c> when it isn't a valid Google token made for this app with a
    /// verified email.
    /// </summary>
    /// <param name="accessToken">The token.</param>
    Task<GoogleUser?> VerifyAsync(string accessToken);
}
