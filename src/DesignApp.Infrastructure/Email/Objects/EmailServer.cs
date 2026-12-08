namespace DesignApp.Infrastructure.Email;

/// <summary>The mail server one email goes to.</summary>
/// <param name="Host">Its address.</param>
/// <param name="Port">Its port.</param>
/// <param name="UserName">The account to sign in with; empty when it asks for none.</param>
/// <param name="Password">That account's password.</param>
internal sealed record EmailServer(string Host, int Port, string UserName, string Password);
