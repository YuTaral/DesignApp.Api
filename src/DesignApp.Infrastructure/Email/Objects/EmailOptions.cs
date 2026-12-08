namespace DesignApp.Infrastructure.Email;

/// <summary>
/// The <c>Email</c> settings: the SMTP server the app's emails go through (a mail provider; its password belongs in
/// secrets). Locally the AppHost also names a test inbox, which gets every email until a server is set.
/// </summary>
public sealed class EmailOptions
{
    /// <summary>The SMTP server; empty sends to the test inbox, if there is one.</summary>
    public string Host { get; set; } = "";

    /// <summary>The server's port.</summary>
    public int Port { get; set; } = Constants.Email.DefaultPort;

    /// <summary>The address emails come from.</summary>
    public string From { get; set; } = Constants.Email.DefaultFrom;

    /// <summary>The account on the server; empty when it asks for none.</summary>
    public string UserName { get; set; } = "";

    /// <summary>The account's password.</summary>
    public string Password { get; set; } = "";

    /// <summary>The local test inbox's server; empty outside development.</summary>
    public string TestHost { get; set; } = "";

    /// <summary>The test inbox's port.</summary>
    public int TestPort { get; set; }
}
