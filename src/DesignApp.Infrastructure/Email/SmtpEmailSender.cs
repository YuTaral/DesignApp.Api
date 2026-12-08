using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace DesignApp.Infrastructure.Email;

/// <summary>Sends email over SMTP, with TLS and a sign-in when the settings name an account.</summary>
/// <param name="options">The mail server's settings.</param>
public sealed class SmtpEmailSender(IOptions<EmailOptions> options) : IEmailSender
{
    /// <inheritdoc />
    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        var settings = options.Value;

        if (settings.Host.Length == 0)
        {
            throw new InvalidOperationException(Constants.Email.NotSetUp);
        }

        using var mail = new MimeMessage();
        using var client = new SmtpClient { Timeout = (int)Constants.Email.Timeout.TotalMilliseconds };
        var signsIn = settings.UserName.Length > 0;
        // A real server must encrypt before it gets the password; the local test inbox has neither.
        var security = signsIn ? SecureSocketOptions.StartTls : SecureSocketOptions.StartTlsWhenAvailable;

        mail.From.Add(MailboxAddress.Parse(settings.From));
        mail.To.Add(MailboxAddress.Parse(message.To));
        mail.Subject = message.Subject;
        mail.Body = new TextPart(Constants.Email.PlainText) { Text = message.Text };

        await client.ConnectAsync(settings.Host, settings.Port, security, cancellationToken);

        if (signsIn)
        {
            await client.AuthenticateAsync(settings.UserName, settings.Password, cancellationToken);
        }

        await client.SendAsync(new SendRequest(mail), cancellationToken);
        await client.DisconnectAsync(quit: true, cancellationToken);
    }
}
