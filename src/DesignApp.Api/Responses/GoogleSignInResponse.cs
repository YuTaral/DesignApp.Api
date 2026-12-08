namespace DesignApp.Api.Responses;

/// <summary>The answer to a Google sign-in.</summary>
/// <param name="SignedIn">Always true.</param>
/// <param name="Email">The account's email.</param>
/// <param name="PasswordRemoved">Whether the account's old password was removed (see "Forgot password").</param>
internal sealed record GoogleSignInResponse(bool SignedIn, string? Email, bool PasswordRemoved);
