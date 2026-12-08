namespace DesignApp.Infrastructure.Identity;

/// <summary>Who a checked Google sign-in belongs to.</summary>
/// <param name="Subject">Google's lasting id of the person.</param>
/// <param name="Email">Their email, verified by Google.</param>
/// <param name="OwnsEmail">
/// Whether Google runs the mailbox (Gmail or a Google Workspace domain), so it knows who has it today. For other
/// addresses it only checked them once, when the Google account was made.
/// </param>
public sealed record GoogleUser(string Subject, string Email, bool OwnsEmail);
