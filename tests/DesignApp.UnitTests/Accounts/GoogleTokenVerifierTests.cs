using System.Net;
using System.Text;
using DesignApp.Infrastructure.Identity;
using Microsoft.Extensions.Options;

namespace DesignApp.UnitTests.Accounts;

/// <summary>Which Google tokens sign someone in, with Google's two answers faked.</summary>
public class GoogleTokenVerifierTests
{
    private const string ClientId = "our-app.apps.googleusercontent.com";

    [Fact]
    public async Task A_token_made_for_this_app_says_who_it_is()
    {
        var user = await VerifyAsync(ClientId, """{"sub":"7","email":"ann@gmail.com","email_verified":true}""");

        Assert.Equal(new GoogleUser("7", "ann@gmail.com", true), user);
    }

    [Fact]
    public async Task Only_gmail_and_workspace_addresses_are_googles_own()
    {
        var other = await VerifyAsync(ClientId, """{"sub":"7","email":"ann@example.com","email_verified":true}""");
        var work = await VerifyAsync(ClientId, """{"sub":"7","email":"ann@example.com","email_verified":true,"hd":"example.com"}""");

        Assert.False(other!.OwnsEmail);
        Assert.True(work!.OwnsEmail);
    }

    [Fact]
    public async Task A_token_made_for_another_app_is_refused()
    {
        Assert.Null(await VerifyAsync("someone-else", """{"sub":"7","email":"ann@gmail.com","email_verified":true}"""));
    }

    [Fact]
    public async Task An_unverified_email_or_a_refused_token_is_refused()
    {
        Assert.Null(await VerifyAsync(ClientId, """{"sub":"7","email":"ann@gmail.com","email_verified":false}"""));
        Assert.Null(await VerifyAsync(ClientId, "{}", HttpStatusCode.BadRequest));
    }

    /// <summary>Verifies a token Google answers about with the given audience and profile.</summary>
    /// <param name="audience">The app the token was made for.</param>
    /// <param name="profile">Google's answer about the person, as JSON.</param>
    /// <param name="status">The status of both answers.</param>
    private static async Task<GoogleUser?> VerifyAsync(string audience, string profile, HttpStatusCode status = HttpStatusCode.OK)
    {
        using var google = new FakeGoogle($$"""{"aud":"{{audience}}"}""", profile, status);
        using var http = new HttpClient(google);
        var verifier = new GoogleTokenVerifier(http, Options.Create(new GoogleOptions { ClientId = ClientId }));

        return await verifier.VerifyAsync("a token");
    }

    /// <summary>Answers the token question, then the profile question.</summary>
    private sealed class FakeGoogle(string token, string profile, HttpStatusCode status) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var body = request.RequestUri!.AbsolutePath.EndsWith("tokeninfo", StringComparison.Ordinal) ? token : profile;
            var response = new HttpResponseMessage(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };

            return Task.FromResult(response);
        }
    }
}
