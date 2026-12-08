namespace DesignApp.Infrastructure.Identity;

/// <summary>The <c>Google</c> settings of "Sign in with Google".</summary>
public sealed class GoogleOptions
{
    /// <summary>The OAuth client's id (public); empty turns Google sign-in off.</summary>
    public string ClientId { get; set; } = "";
}
