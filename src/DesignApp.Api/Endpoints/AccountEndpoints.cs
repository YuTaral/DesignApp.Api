using System.ComponentModel.DataAnnotations;
using DesignApp.Api.Helpers;
using DesignApp.Api.Requests;
using DesignApp.Api.Responses;
using DesignApp.Api.Services;
using DesignApp.Application.UseCases;
using DesignApp.Infrastructure.Identity;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace DesignApp.Api.Endpoints;

/// <summary>The <c>/api/account</c> endpoints: sign up, sign in (also with Google), sign out, password reset, and who is signed in.</summary>
internal static class AccountEndpoints
{
    /// <summary>Maps the account endpoints under <c>/account</c>.</summary>
    /// <param name="api">The <c>/api</c> route group.</param>
    /// <returns>The same group, for chaining.</returns>
    public static RouteGroupBuilder MapAccountEndpoints(this RouteGroupBuilder api)
    {
        var account = api.MapGroup(Constants.Routes.Account).WithTags(Constants.OpenApi.AccountTag);

        account.MapGet(Constants.Routes.Root, GetAsync)
            .WithName("GetAccount")
            .WithSummary("Says whether the browser is signed in, and as whom.");

        account.MapPost(Constants.Routes.SignUp, SignUpAsync)
            .WithName("SignUp")
            .WithSummary("Creates an account with an email and a password, signs in, and moves this browser's guest rooms into it.")
            .RequireRateLimiting(Constants.RateLimits.AccountsPolicy);

        account.MapPost(Constants.Routes.SignIn, SignInAsync)
            .WithName("SignIn")
            .WithSummary("Signs in with an email and a password, and moves this browser's guest rooms into the account.")
            .WithDescription($"After {Constants.Accounts.MaxFailedAttempts} wrong passwords in a row the account is locked for {Constants.Accounts.LockoutTime.TotalMinutes} minutes.")
            .RequireRateLimiting(Constants.RateLimits.AccountsPolicy);

        account.MapPost(Constants.Routes.SignOut, SignOutAsync)
            .WithName("SignOut")
            .WithSummary("Signs out. The browser continues as a new guest.");

        account.MapGet(Constants.Routes.AccountOptions, GetOptions)
            .WithName("GetAccountOptions")
            .WithSummary("The other ways to sign in this server offers.");

        account.MapPost(Constants.Routes.GoogleSignIn, GoogleSignInAsync)
            .WithName("SignInWithGoogle")
            .WithSummary("Signs in with Google's token, creating or linking the account, and moves this browser's guest rooms into it.")
            .RequireRateLimiting(Constants.RateLimits.AccountsPolicy);

        account.MapPost(Constants.Routes.ForgotPassword, ForgotPasswordAsync)
            .WithName("ForgotPassword")
            .WithSummary("Emails a link to choose a new password. Answers the same whether or not the email has an account.")
            .RequireRateLimiting(Constants.RateLimits.EmailsPolicy);

        account.MapPost(Constants.Routes.ResetPassword, ResetPasswordAsync)
            .WithName("ResetPassword")
            .WithSummary("Sets a new password from an emailed link.")
            .RequireRateLimiting(Constants.RateLimits.AccountsPolicy);

        return api;
    }

    /// <summary><c>GET /api/account/options</c>.</summary>
    /// <param name="google">The Google settings.</param>
    private static Ok<AccountOptionsResponse> GetOptions(IOptions<GoogleOptions> google)
    {
        var clientId = google.Value.ClientId;

        return TypedResults.Ok(new AccountOptionsResponse(clientId.Length > 0 ? clientId : null));
    }

    /// <summary><c>POST /api/account/google</c>.</summary>
    /// <param name="request">Google's token.</param>
    /// <param name="google">Checks the token.</param>
    /// <param name="accounts">Finds, links or creates the account.</param>
    /// <param name="users">Says whether the account is locked.</param>
    /// <param name="signIn">Sets the sign-in cookie.</param>
    /// <param name="saveGuestRooms">Moves the guest's rooms.</param>
    /// <param name="http">The request, for the guest cookie.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>200 with the account, 400 when Google sign-in can't be used, or 429 while the account is locked.</returns>
    private static async Task<Results<Ok<GoogleSignInResponse>, ProblemHttpResult>> GoogleSignInAsync(
        GoogleSignInRequest request, IGoogleTokenVerifier google, GoogleAccounts accounts, UserManager<AppUser> users,
        SignInManager<AppUser> signIn, SaveGuestRooms saveGuestRooms, HttpContext http, CancellationToken cancellationToken)
    {
        var person = string.IsNullOrWhiteSpace(request.AccessToken) ? null : await google.VerifyAsync(request.AccessToken);

        if (person is null)
        {
            return Problems.BadRequest(Constants.Messages.GoogleFailed, Constants.Titles.SignInFailed);
        }

        var account = await accounts.FindOrCreateAsync(person);

        if (account.User is not { } user)
        {
            return Problems.BadRequest(account.Problem!, Constants.Titles.SignInFailed);
        }

        if (await users.IsLockedOutAsync(user))
        {
            return LockedOut();
        }

        await signIn.SignInAsync(user, isPersistent: true);
        await SaveGuestRoomsAsync(saveGuestRooms, http, user, cancellationToken);

        return TypedResults.Ok(new GoogleSignInResponse(true, user.Email, account.PasswordRemoved));
    }

    /// <summary><c>POST /api/account/forgot-password</c>.</summary>
    /// <param name="request">The email.</param>
    /// <param name="resets">Sends the link.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>204, or 400 without a usable email.</returns>
    private static async Task<Results<NoContent, ProblemHttpResult>> ForgotPasswordAsync(
        ForgotPasswordRequest request, PasswordResets resets, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return Problems.BadRequest(Constants.Messages.EnterEmail, Constants.Titles.ResetFailed);
        }

        // A typo that can't be an address: say so rather than "check your email".
        if (!new EmailAddressAttribute().IsValid(request.Email.Trim()))
        {
            return Problems.BadRequest(Constants.Messages.InvalidEmail, Constants.Titles.ResetFailed);
        }

        await resets.SendLinkAsync(request.Email.Trim(), cancellationToken);

        return TypedResults.NoContent();
    }

    /// <summary><c>POST /api/account/reset-password</c>.</summary>
    /// <param name="request">The link's email and code, and the new password.</param>
    /// <param name="resets">Applies the password.</param>
    /// <param name="signIn">Signs this browser out, to sign in with the new password.</param>
    /// <returns>204, or 400 with what to fix.</returns>
    private static async Task<Results<NoContent, ProblemHttpResult>> ResetPasswordAsync(
        ResetPasswordRequest request, PasswordResets resets, SignInManager<AppUser> signIn)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Token))
        {
            return Problems.BadRequest(Constants.Messages.ResetLinkInvalid, Constants.Titles.ResetFailed);
        }

        if (string.IsNullOrEmpty(request.Password))
        {
            return Problems.BadRequest(Constants.Messages.EnterPassword, Constants.Titles.ResetFailed);
        }

        var errors = await resets.ResetAsync(request.Email.Trim(), request.Token, request.Password);

        if (errors.Count > 0)
        {
            return Problems.BadRequest(Describe(errors), Constants.Titles.ResetFailed);
        }

        await signIn.SignOutAsync();

        return TypedResults.NoContent();
    }

    /// <summary><c>GET /api/account</c>.</summary>
    /// <param name="http">The request.</param>
    private static Ok<AccountResponse> GetAsync(HttpContext http)
    {
        return TypedResults.Ok(AccountResponse.From(http.User));
    }

    /// <summary><c>POST /api/account/sign-up</c>.</summary>
    /// <param name="request">The email and password.</param>
    /// <param name="users">Creates the account.</param>
    /// <param name="signIn">Sets the sign-in cookie.</param>
    /// <param name="saveGuestRooms">Moves the guest's rooms.</param>
    /// <param name="http">The request, for the guest cookie.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>200 with the account, or 400 with what to fix.</returns>
    private static async Task<Results<Ok<AccountResponse>, ProblemHttpResult>> SignUpAsync(
        CredentialsRequest request, UserManager<AppUser> users, SignInManager<AppUser> signIn,
        SaveGuestRooms saveGuestRooms, HttpContext http, CancellationToken cancellationToken)
    {
        if (Missing(request) is { } missing)
        {
            return Problems.BadRequest(missing, Constants.Titles.SignUpFailed);
        }

        var email = request.Email!.Trim();
        var user = new AppUser { UserName = email, Email = email };
        var created = await users.CreateAsync(user, request.Password!);

        if (!created.Succeeded)
        {
            return Problems.BadRequest(Describe(created.Errors), Constants.Titles.SignUpFailed);
        }

        await signIn.SignInAsync(user, isPersistent: true);
        await SaveGuestRoomsAsync(saveGuestRooms, http, user, cancellationToken);

        return TypedResults.Ok(new AccountResponse(true, email));
    }

    /// <summary><c>POST /api/account/sign-in</c>.</summary>
    /// <param name="request">The email and password.</param>
    /// <param name="users">Finds the account.</param>
    /// <param name="signIn">Checks the password and sets the sign-in cookie.</param>
    /// <param name="saveGuestRooms">Moves the guest's rooms.</param>
    /// <param name="http">The request, for the guest cookie.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>200 with the account, 400 for wrong details, or 429 while the account is locked.</returns>
    private static async Task<Results<Ok<AccountResponse>, ProblemHttpResult>> SignInAsync(
        CredentialsRequest request, UserManager<AppUser> users, SignInManager<AppUser> signIn,
        SaveGuestRooms saveGuestRooms, HttpContext http, CancellationToken cancellationToken)
    {
        if (Missing(request) is { } missing)
        {
            return Problems.BadRequest(missing, Constants.Titles.SignInFailed);
        }

        var user = await users.FindByEmailAsync(request.Email!.Trim());

        if (user is null)
        {
            return Problems.BadRequest(Constants.Messages.WrongCredentials, Constants.Titles.SignInFailed);
        }

        var result = await signIn.PasswordSignInAsync(user, request.Password!, isPersistent: true, lockoutOnFailure: true);

        if (result.IsLockedOut)
        {
            return LockedOut();
        }

        if (!result.Succeeded)
        {
            return Problems.BadRequest(Constants.Messages.WrongCredentials, Constants.Titles.SignInFailed);
        }

        await SaveGuestRoomsAsync(saveGuestRooms, http, user, cancellationToken);

        return TypedResults.Ok(new AccountResponse(true, user.Email));
    }

    /// <summary><c>POST /api/account/sign-out</c>.</summary>
    /// <param name="signIn">Removes the sign-in cookie.</param>
    /// <returns>204.</returns>
    private static async Task<NoContent> SignOutAsync(SignInManager<AppUser> signIn)
    {
        await signIn.SignOutAsync();

        return TypedResults.NoContent();
    }

    /// <summary>Moves the browser's guest rooms into the account and forgets the guest id.</summary>
    /// <param name="saveGuestRooms">The use case.</param>
    /// <param name="http">The request.</param>
    /// <param name="user">The account just signed in to.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    private static async Task SaveGuestRoomsAsync(SaveGuestRooms saveGuestRooms, HttpContext http, AppUser user, CancellationToken cancellationToken)
    {
        if (GuestCookie.Read(http) is not { } guestId)
        {
            return;
        }

        await saveGuestRooms.HandleAsync(guestId, user.Id, cancellationToken);
        GuestCookie.Clear(http);
    }

    /// <summary>What's missing from the form, or <c>null</c> when both fields are filled in.</summary>
    /// <param name="request">The form.</param>
    private static string? Missing(CredentialsRequest request)
    {
        return string.IsNullOrWhiteSpace(request.Email) ? Constants.Messages.EnterEmail
        : string.IsNullOrEmpty(request.Password) ? Constants.Messages.EnterPassword
        : null;
    }

    /// <summary>The answer while an account is locked.</summary>
    private static ProblemHttpResult LockedOut()
    {
        return Problems.Problem(Constants.Messages.LockedOut, StatusCodes.Status429TooManyRequests, Constants.Titles.SignInFailed);
    }

    /// <summary>Identity's errors in the app's words.</summary>
    /// <param name="errors">Why the account couldn't be created or its password changed.</param>
    private static string Describe(IEnumerable<IdentityError> errors)
    {
        return string.Join(" ", errors
            .Select(e => e.Code switch
            {
                Constants.Accounts.ErrorCodes.DuplicateUserName or Constants.Accounts.ErrorCodes.DuplicateEmail => Constants.Messages.EmailTaken,
                Constants.Accounts.ErrorCodes.InvalidEmail or Constants.Accounts.ErrorCodes.InvalidUserName => Constants.Messages.InvalidEmail,
                Constants.Accounts.ErrorCodes.PasswordTooShort => Constants.Messages.PasswordTooShort,
                Constants.Accounts.ErrorCodes.InvalidToken => Constants.Messages.ResetLinkInvalid,
                _ => e.Description,
            })
            .Select(ErrorText.Translate)
            .Distinct());
    }
}
