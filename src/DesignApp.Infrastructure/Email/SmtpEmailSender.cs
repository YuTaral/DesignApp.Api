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
        var server = ServerFor(settings, message.To);

        using var mail = new MimeMessage();
        using var client = new SmtpClient { Timeout = (int)Constants.Email.Timeout.TotalMilliseconds };
        var signsIn = server.UserName.Length > 0;
        // A real server must encrypt before it gets the password; the local test inbox has neither.
        var security = signsIn ? SecureSocketOptions.StartTls : SecureSocketOptions.StartTlsWhenAvailable;

        mail.From.Add(MailboxAddress.Parse(settings.From));
        mail.To.Add(MailboxAddress.Parse(message.To));
        mail.Subject = message.Subject;
        mail.Body = new BodyBuilder { TextBody = message.Text, HtmlBody = message.Html }.ToMessageBody();

        await client.ConnectAsync(server.Host, server.Port, security, cancellationToken);

        if (signsIn)
        {
            await client.AuthenticateAsync(server.UserName, server.Password, cancellationToken);
        }

        await client.SendAsync(new SendRequest(mail), cancellationToken);
        await client.DisconnectAsync(quit: true, cancellationToken);
    }

    /// <summary>
    /// The configured server, or the test inbox when there is none. Made-up addresses such as the browser tests'
    /// <c>@example.com</c> always go to the test inbox: no real server can deliver them, and bounces count against the
    /// sender.
    /// </summary>
    /// <param name="settings">The settings.</param>
    /// <param name="to">The recipient.</param>
    internal static EmailServer ServerFor(EmailOptions settings, string to)
    {
        var madeUp = Constants.Email.MadeUpDomains.Any(domain =>
            to.EndsWith("@" + domain, StringComparison.OrdinalIgnoreCase) || to.EndsWith("." + domain, StringComparison.OrdinalIgnoreCase));

        if (settings.TestHost.Length > 0 && (madeUp || settings.Host.Length == 0))
        {
            return new EmailServer(settings.TestHost, settings.TestPort, "", "");
        }

        if (settings.Host.Length == 0)
        {
            throw new InvalidOperationException(Constants.Email.NotSetUp);
        }

        return new EmailServer(settings.Host, settings.Port, settings.UserName, settings.Password);
    }
}
