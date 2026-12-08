using DesignApp.Infrastructure.Identity;

namespace DesignApp.Api.Services;

/// <summary>The outcome of looking up a Google user's account.</summary>
/// <param name="User">The account, or <c>null</c> when it can't be used.</param>
/// <param name="PasswordRemoved">Whether linking removed a password nobody had proven to own.</param>
/// <param name="Problem">Why there is no account, in the app's words.</param>
internal sealed record GoogleAccount(AppUser? User, bool PasswordRemoved = false, string? Problem = null);
