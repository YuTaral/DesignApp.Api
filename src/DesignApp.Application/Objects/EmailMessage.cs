namespace DesignApp.Application.Objects;

/// <summary>A plain-text email to send.</summary>
/// <param name="To">The recipient's address.</param>
/// <param name="Subject">The subject line.</param>
/// <param name="Text">The body.</param>
public sealed record EmailMessage(string To, string Subject, string Text);
