using DesignApp.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace DesignApp.Api.Services;

/// <summary>Finds, links or creates the account of someone who signed in with Google.</summary>
/// <param name="users">The accounts.</param>
internal sealed class GoogleAccounts(UserManager<AppUser> users)
{
    /// <summary>
    /// The account for the Google user: the one already linked, else the one with the same email (linking it), else a
    /// new one without a password.
    /// </summary>
    /// <param name="google">The checked Google sign-in.</param>
    /// <returns>The account, or why there is none.</returns>
    public async Task<GoogleAccount> FindOrCreateAsync(GoogleUser google)
    {
        var login = new UserLoginInfo(Constants.Accounts.Google, google.Subject, Constants.Accounts.Google);
        var linked = await users.FindByLoginAsync(login.LoginProvider, login.ProviderKey);

        if (linked is not null)
        {
            return new GoogleAccount(linked);
        }

        var user = await users.FindByEmailAsync(google.Email);
        var passwordRemoved = false;

        if (user is null)
        {
            user = new AppUser { UserName = google.Email, Email = google.Email, EmailConfirmed = true };

            var created = await users.CreateAsync(user);

            if (!created.Succeeded)
            {
                return new GoogleAccount(null, Problem: Constants.Messages.GoogleFailed);
            }
        }
        else
        {
            if (!google.OwnsEmail)
            {
                return new GoogleAccount(null, Problem: Constants.Messages.GoogleUsePassword);
            }

            if (!user.EmailConfirmed)
            {
                passwordRemoved = await TakeOverAsync(user);
            }
        }

        var added = await users.AddLoginAsync(user, login);

        return added.Succeeded
            ? new GoogleAccount(user, passwordRemoved)
            : new GoogleAccount(null, Problem: Constants.Messages.GoogleFailed);
    }

    /// <summary>
    /// Sign-up doesn't check emails, so someone else may have made this account with the owner's address. Now that the
    /// owner is here, the old password and every signed-in browser stop working.
    /// </summary>
    /// <param name="user">The account with an unchecked email.</param>
    /// <returns>Whether there was a password to remove.</returns>
    private async Task<bool> TakeOverAsync(AppUser user)
    {
        var hadPassword = await users.HasPasswordAsync(user);

        if (hadPassword)
        {
            await users.RemovePasswordAsync(user);
        }

        user.EmailConfirmed = true;
        await users.UpdateSecurityStampAsync(user);

        return hadPassword;
    }
}
