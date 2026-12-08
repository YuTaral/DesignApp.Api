namespace DesignApp.Api.Requests;

/// <summary>Body of <c>POST /api/account/forgot-password</c>.</summary>
/// <param name="Email">The account's email.</param>
internal sealed record ForgotPasswordRequest(string? Email);
