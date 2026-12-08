namespace DesignApp.Application.Objects;

/// <summary>An email to send, as HTML with a plain-text copy for readers that show no HTML.</summary>
/// <param name="To">The recipient's address.</param>
/// <param name="Subject">The subject line.</param>
/// <param name="Text">The plain-text body.</param>
/// <param name="Html">The HTML body.</param>
public sealed record EmailMessage(string To, string Subject, string Text, string Html);
