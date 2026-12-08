using DesignApp.Application.Objects;

namespace DesignApp.Application.Interfaces;

/// <summary>Sends the app's emails.</summary>
public interface IEmailSender
{
    /// <summary>Sends one email. Throws when it can't be handed to the mail server.</summary>
    /// <param name="message">The email.</param>
    /// <param name="cancellationToken">Cancels the sending.</param>
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken);
}
