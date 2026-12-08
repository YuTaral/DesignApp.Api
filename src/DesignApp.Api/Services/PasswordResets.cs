using System.Text;
using DesignApp.Api.Helpers;
using DesignApp.Application.Interfaces;
using DesignApp.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;

namespace DesignApp.Api.Services;

/// <summary>Emails a link to choose a new password, and applies the new password.</summary>
/// <param name="users">The accounts.</param>
/// <param name="email">Sends the link.</param>
/// <param name="configuration">Where the web app is.</param>
/// <param name="cooldown">Spaces out the emails to one account.</param>
/// <param name="logger">Records emails that couldn't be sent.</param>
internal sealed partial class PasswordResets(
    UserManager<AppUser> users, IEmailSender email, IConfiguration configuration, ResetEmailCooldown cooldown,
    ILogger<PasswordResets> logger)
{
    /// <summary>
    /// Sends the link when the address has an account. The caller learns nothing either way, so the answer never says
    /// which emails have accounts; a failure to send is only logged. A second ask within a minute sends nothing.
    /// </summary>
    /// <param name="address">The email typed in.</param>
    /// <param name="cancellationToken">Cancels the sending.</param>
    public async Task SendLinkAsync(string address, CancellationToken cancellationToken)
    {
        var user = await users.FindByEmailAsync(address);

        if (user?.Email is null)
        {
            return;
        }

        // The web app's address comes from the settings, never from the request: a forged Host header must not
        // put someone else's site into the email.
        var web = configuration[Constants.Http.WebPublicUrlKey];

        if (string.IsNullOrWhiteSpace(web))
        {
            LogNoWebAddress();

            return;
        }

        if (!cooldown.TryStart(user.Id))
        {
            return;
        }

        var token = await users.GeneratePasswordResetTokenAsync(user);
        var code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
        // In the fragment, which browsers don't send to servers, so the code stays out of their logs.
        var link = $"{web.TrimEnd('/')}{Constants.Accounts.ResetPage}#email={Uri.EscapeDataString(user.Email)}&token={code}";
        var message = ResetPasswordEmail.Create(user.Email, link);

        try
        {
            await email.SendAsync(message, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            cooldown.End(user.Id);
            LogNotSent(exception);
        }
    }

    /// <summary>
    /// Sets the new password from an emailed link. The link works once. It also proves the address is the account's
    /// owner's, and lifts a lock from wrong passwords.
    /// </summary>
    /// <param name="address">The account's email, from the link.</param>
    /// <param name="code">The link's code.</param>
    /// <param name="password">The new password.</param>
    /// <returns>The errors, none when the password was changed; an unusable link is one invalid-token error.</returns>
    public async Task<IReadOnlyList<IdentityError>> ResetAsync(string address, string code, string password)
    {
        var user = await users.FindByEmailAsync(address);
        var token = Decode(code);

        if (user is null || token is null)
        {
            return [users.ErrorDescriber.InvalidToken()];
        }

        var reset = await users.ResetPasswordAsync(user, token, password);

        if (!reset.Succeeded)
        {
            return [.. reset.Errors];
        }

        user.EmailConfirmed = true;
        user.LockoutEnd = null;
        user.AccessFailedCount = 0;
        await users.UpdateAsync(user);

        return [];
    }

    /// <summary>The token in a link's code, or <c>null</c> when the code is damaged.</summary>
    /// <param name="code">The code.</param>
    private static string? Decode(string code)
    {
        try
        {
            return Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
        }
        catch (FormatException)
        {
            return null;
        }
    }

    /// <summary>Records that no link could be written.</summary>
    [LoggerMessage(Level = LogLevel.Error, Message = "Web:PublicUrl isn't set, so no password reset email was sent")]
    private partial void LogNoWebAddress();

    /// <summary>Records that the mail server didn't take the email.</summary>
    /// <param name="error">Why.</param>
    [LoggerMessage(Level = LogLevel.Error, Message = "Couldn't send a password reset email")]
    private partial void LogNotSent(Exception error);
}
