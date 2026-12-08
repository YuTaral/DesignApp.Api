using System.Collections.Concurrent;
using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;

namespace DesignApp.IntegrationTests;

/// <summary>Keeps the emails the API sends instead of sending them.</summary>
public sealed class FakeEmailSender : IEmailSender
{
    /// <summary>The emails, oldest first.</summary>
    public ConcurrentQueue<EmailMessage> Sent { get; } = new();

    /// <inheritdoc />
    public Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        Sent.Enqueue(message);

        return Task.CompletedTask;
    }
}
