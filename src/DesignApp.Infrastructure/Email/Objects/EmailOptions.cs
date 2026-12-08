namespace DesignApp.Infrastructure.Email;

/// <summary>
/// The <c>Email</c> settings: the SMTP server the app's emails go through. Locally the AppHost points them at a
/// test inbox; in production they name a mail provider (its password belongs in secrets).
/// </summary>
public sealed class EmailOptions
{
    /// <summary>The SMTP server; empty means email isn't set up.</summary>
    public string Host { get; set; } = "";

    /// <summary>The server's port.</summary>
    public int Port { get; set; } = Constants.Email.DefaultPort;

    /// <summary>The address emails come from.</summary>
    public string From { get; set; } = Constants.Email.DefaultFrom;

    /// <summary>The account on the server; empty when it asks for none.</summary>
    public string UserName { get; set; } = "";

    /// <summary>The account's password.</summary>
    public string Password { get; set; } = "";
}
