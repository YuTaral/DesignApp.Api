using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace DesignApp.IntegrationTests;

/// <summary>
/// End-to-end tests of password reset and Google sign-in over HTTP, with the emails caught and Google's tokens faked
/// (see <see cref="ApiFactory"/>).
/// </summary>
/// <param name="factory">The API running against test containers.</param>
public partial class SignInHelpApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Password = "correct horse battery";
    private const string NewPassword = "a different password";

    [Fact]
    public async Task A_reset_link_sets_a_new_password_once()
    {
        var email = NewEmail();
        using var browser = factory.CreateClient();

        await SignUpAsync(browser, email);

        using var asked = await browser.PostAsJsonAsync("/api/account/forgot-password", new { email = $" {email.ToUpperInvariant()} " });

        Assert.Equal(HttpStatusCode.NoContent, asked.StatusCode);

        var link = LinkTo(email);

        Assert.StartsWith(ApiFactory.WebAddress + "/reset-password#", link.Url, StringComparison.Ordinal);
        Assert.Equal(DesignApp.Api.Constants.Messages.PasswordTooShort,
            await ProblemAsync(await browser.PostAsJsonAsync("/api/account/reset-password", new { link.Email, link.Token, password = "short" })));

        using var reset = await browser.PostAsJsonAsync("/api/account/reset-password", new { link.Email, link.Token, password = NewPassword });

        Assert.Equal(HttpStatusCode.NoContent, reset.StatusCode);
        Assert.False((await AccountAsync(browser)).SignedIn);
        Assert.Equal(DesignApp.Api.Constants.Messages.ResetLinkInvalid,
            await ProblemAsync(await browser.PostAsJsonAsync("/api/account/reset-password", new { link.Email, link.Token, password = Password })));
        Assert.Equal(DesignApp.Api.Constants.Messages.WrongCredentials,
            await ProblemAsync(await browser.PostAsJsonAsync("/api/account/sign-in", new { email, password = Password })));

        using var signIn = await browser.PostAsJsonAsync("/api/account/sign-in", new { email, password = NewPassword });

        Assert.Equal(HttpStatusCode.OK, signIn.StatusCode);
    }

    [Fact]
    public async Task Asking_for_a_link_never_says_whether_the_email_has_an_account()
    {
        var email = NewEmail();
        using var browser = factory.CreateClient();

        using var asked = await browser.PostAsJsonAsync("/api/account/forgot-password", new { email });

        Assert.Equal(HttpStatusCode.NoContent, asked.StatusCode);
        Assert.DoesNotContain(factory.Emails, m => m.To == email);
        Assert.Equal(DesignApp.Api.Constants.Messages.ResetLinkInvalid,
            await ProblemAsync(await browser.PostAsJsonAsync("/api/account/reset-password", new { email, token = "bm90aGluZw", password = NewPassword })));
        Assert.Equal(DesignApp.Api.Constants.Messages.ResetLinkInvalid,
            await ProblemAsync(await browser.PostAsJsonAsync("/api/account/reset-password", new { email, token = "%%%", password = NewPassword })));
        Assert.Equal(DesignApp.Api.Constants.Messages.EnterEmail,
            await ProblemAsync(await browser.PostAsJsonAsync("/api/account/forgot-password", new { email = " " })));
        Assert.Equal(DesignApp.Api.Constants.Messages.InvalidEmail,
            await ProblemAsync(await browser.PostAsJsonAsync("/api/account/forgot-password", new { email = "not an email" })));
    }

    [Fact]
    public async Task A_reset_unlocks_an_account_locked_by_wrong_passwords()
    {
        var email = NewEmail();
        using var browser = factory.CreateClient();

        await SignUpAsync(factory.CreateClient(), email);

        for (var attempt = 0; attempt < DesignApp.Api.Constants.Accounts.MaxFailedAttempts; attempt++)
        {
            (await browser.PostAsJsonAsync("/api/account/sign-in", new { email, password = "guess " + attempt })).Dispose();
        }

        (await browser.PostAsJsonAsync("/api/account/forgot-password", new { email })).EnsureSuccessStatusCode();

        var link = LinkTo(email);

        (await browser.PostAsJsonAsync("/api/account/reset-password", new { link.Email, link.Token, password = NewPassword })).EnsureSuccessStatusCode();

        using var signIn = await browser.PostAsJsonAsync("/api/account/sign-in", new { email, password = NewPassword });

        Assert.Equal(HttpStatusCode.OK, signIn.StatusCode);
    }

    [Fact]
    public async Task Google_makes_an_account_keeps_the_guests_rooms_and_finds_it_again()
    {
        var email = NewEmail();
        var credential = factory.Google.Add(new GoogleUser(Guid.NewGuid().ToString(), email, OwnsEmail: false));
        using var browser = factory.CreateClient();
        var room = await UploadAsync(browser);

        using var first = await browser.PostAsJsonAsync("/api/account/google", new { accessToken = credential });

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(new AccountDto(true, email), await AccountAsync(browser));
        Assert.Equal(HttpStatusCode.OK, (await browser.GetAsync($"/api/rooms/{room}")).StatusCode);

        using var other = factory.CreateClient();
        using var again = await other.PostAsJsonAsync("/api/account/google", new { accessToken = credential });

        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await other.GetAsync($"/api/rooms/{room}")).StatusCode);
        Assert.Equal(DesignApp.Api.Constants.Messages.GoogleFailed,
            await ProblemAsync(await other.PostAsJsonAsync("/api/account/google", new { accessToken = "forged" })));
    }

    [Fact]
    public async Task Google_takes_over_an_account_whose_email_nobody_proved()
    {
        var email = NewEmail();
        var credential = factory.Google.Add(new GoogleUser(Guid.NewGuid().ToString(), email, OwnsEmail: true));
        using var stranger = factory.CreateClient();
        using var owner = factory.CreateClient();

        await SignUpAsync(stranger, email);

        using var signIn = await owner.PostAsJsonAsync("/api/account/google", new { accessToken = credential });

        Assert.True((await signIn.Content.ReadFromJsonAsync<GoogleDto>())!.PasswordRemoved);
        Assert.Equal(DesignApp.Api.Constants.Messages.WrongCredentials,
            await ProblemAsync(await factory.CreateClient().PostAsJsonAsync("/api/account/sign-in", new { email, password = Password })));
    }

    [Fact]
    public async Task Google_keeps_the_password_of_a_proven_email_and_wont_join_one_it_cant_vouch_for()
    {
        var email = NewEmail();
        var unsure = factory.Google.Add(new GoogleUser(Guid.NewGuid().ToString(), email, OwnsEmail: false));
        var sure = factory.Google.Add(new GoogleUser(Guid.NewGuid().ToString(), email, OwnsEmail: true));
        using var browser = factory.CreateClient();

        await SignUpAsync(browser, email);

        Assert.Equal(DesignApp.Api.Constants.Messages.GoogleUsePassword,
            await ProblemAsync(await browser.PostAsJsonAsync("/api/account/google", new { accessToken = unsure })));

        (await browser.PostAsJsonAsync("/api/account/forgot-password", new { email })).EnsureSuccessStatusCode();

        var link = LinkTo(email);

        (await browser.PostAsJsonAsync("/api/account/reset-password", new { link.Email, link.Token, password = NewPassword })).EnsureSuccessStatusCode();

        using var google = await browser.PostAsJsonAsync("/api/account/google", new { accessToken = sure });

        Assert.False((await google.Content.ReadFromJsonAsync<GoogleDto>())!.PasswordRemoved);

        using var signIn = await browser.PostAsJsonAsync("/api/account/sign-in", new { email, password = NewPassword });

        Assert.Equal(HttpStatusCode.OK, signIn.StatusCode);
    }

    [Fact]
    public async Task A_new_password_signs_out_the_other_browsers_at_their_next_check()
    {
        var email = NewEmail();
        // Checked on every request here; every 30 minutes in the app.
        using var app = factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            services.Configure<SecurityStampValidatorOptions>(options => options.ValidationInterval = TimeSpan.Zero)));
        using var other = app.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        using var browser = app.CreateClient(new() { BaseAddress = new Uri("https://localhost") });

        await SignUpAsync(other, email);

        Assert.True((await AccountAsync(other)).SignedIn);

        (await browser.PostAsJsonAsync("/api/account/forgot-password", new { email })).EnsureSuccessStatusCode();

        var link = LinkTo(email);

        (await browser.PostAsJsonAsync("/api/account/reset-password", new { link.Email, link.Token, password = NewPassword })).EnsureSuccessStatusCode();

        Assert.False((await AccountAsync(other)).SignedIn);
    }

    [Fact]
    public async Task Asking_again_within_a_minute_sends_nothing_more()
    {
        var email = NewEmail();
        using var browser = factory.CreateClient();

        await SignUpAsync(browser, email);

        using var first = await browser.PostAsJsonAsync("/api/account/forgot-password", new { email });
        using var again = await factory.CreateClient().PostAsJsonAsync("/api/account/forgot-password", new { email });

        Assert.Equal(HttpStatusCode.NoContent, again.StatusCode);

        var message = Assert.Single(factory.Emails, m => m.To == email);

        Assert.Contains(">" + DesignApp.Api.Constants.Messages.ResetButton + "</a>", message.Html, StringComparison.Ordinal);
    }

    /// <summary>The newest reset link emailed to the address.</summary>
    /// <param name="email">The recipient.</param>
    private (string Url, string Email, string Token) LinkTo(string email)
    {
        var message = factory.Emails.Last(m => m.To == email);
        var url = LinkPattern().Match(message.Text).Value;
        var parts = url[(url.IndexOf('#', StringComparison.Ordinal) + 1)..]
            .Split('&')
            .Select(part => part.Split('=', 2))
            .ToDictionary(part => part[0], part => Uri.UnescapeDataString(part[1]));

        return (url, parts["email"], parts["token"]);
    }

    [GeneratedRegex(@"https?://\S+")]
    private static partial Regex LinkPattern();

    /// <summary>A fresh email, so tests sharing the database don't collide.</summary>
    private static string NewEmail()
    {
        return $"user-{Guid.NewGuid():N}@example.com";
    }

    /// <summary>Creates an account with <see cref="Password"/>.</summary>
    /// <param name="browser">The client that signs up.</param>
    /// <param name="email">The account's email.</param>
    private static async Task SignUpAsync(HttpClient browser, string email)
    {
        (await browser.PostAsJsonAsync("/api/account/sign-up", new { email, password = Password })).EnsureSuccessStatusCode();
    }

    /// <summary>Uploads a small photo as the browser and returns the new room's id.</summary>
    /// <param name="browser">The client, with its own cookies.</param>
    private static async Task<Guid> UploadAsync(HttpClient browser)
    {
        using var content = new ByteArrayContent(DesignApp.Tests.TestImages.Create(800, 600));

        content.Headers.ContentType = new(DesignApp.Application.Constants.ContentTypes.Jpeg);
        using var form = new MultipartFormDataContent { { content, "photo", "room.jpg" } };
        using var response = await browser.PostAsync("/api/rooms", form);

        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<IdDto>())!.Id;
    }

    /// <summary>Who the browser is signed in as.</summary>
    /// <param name="browser">The client.</param>
    private static async Task<AccountDto> AccountAsync(HttpClient browser)
    {
        return (await browser.GetFromJsonAsync<AccountDto>("/api/account"))!;
    }

    /// <summary>The detail of a refused request, checking it was refused with 400.</summary>
    /// <param name="response">The response; disposed here.</param>
    private static async Task<string?> ProblemAsync(HttpResponseMessage response)
    {
        using (response)
        {
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            return (await response.Content.ReadFromJsonAsync<ProblemDto>())?.Detail;
        }
    }

    /// <summary>The part of a room the tests read.</summary>
    /// <param name="Id">The room's id.</param>
    private sealed record IdDto(Guid Id);

    /// <summary><c>GET /api/account</c> as a client reads it.</summary>
    /// <param name="SignedIn">Whether an account is signed in.</param>
    /// <param name="Email">Its email.</param>
    private sealed record AccountDto(bool SignedIn, string? Email);

    /// <summary>The part of a Google sign-in's answer the tests read.</summary>
    /// <param name="PasswordRemoved">Whether the old password was removed.</param>
    private sealed record GoogleDto(bool PasswordRemoved);

    /// <summary>A problem response's detail.</summary>
    /// <param name="Detail">What went wrong.</param>
    private sealed record ProblemDto(string? Detail);
}
