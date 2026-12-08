namespace DesignApp.Api.Requests;

/// <summary>Body of <c>POST /api/account/reset-password</c>.</summary>
/// <param name="Email">The account's email, from the emailed link.</param>
/// <param name="Token">The link's code.</param>
/// <param name="Password">The new password.</param>
internal sealed record ResetPasswordRequest(string? Email, string? Token, string? Password);
