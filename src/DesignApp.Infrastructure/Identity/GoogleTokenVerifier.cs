using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.Extensions.Options;

namespace DesignApp.Infrastructure.Identity;

/// <summary>
/// Asks Google about an access token: first which app it was made for, which must be this one (a token another site
/// got for the same person must not sign them in here), then who the person is.
/// </summary>
/// <param name="http">Calls Google.</param>
/// <param name="options">The Google settings.</param>
public sealed class GoogleTokenVerifier(HttpClient http, IOptions<GoogleOptions> options) : IGoogleTokenVerifier
{
    /// <inheritdoc />
    public async Task<GoogleUser?> VerifyAsync(string accessToken)
    {
        var clientId = options.Value.ClientId;

        if (clientId.Length == 0)
        {
            return null;
        }

        using var asked = await http.GetAsync(new Uri(Constants.Google.TokenInfoUrl + Uri.EscapeDataString(accessToken)));

        if (!IsAccepted(asked))
        {
            return null;
        }

        var token = await asked.Content.ReadFromJsonAsync<GoogleToken>();

        if (token?.Aud != clientId)
        {
            return null;
        }

        using var request = new HttpRequestMessage(HttpMethod.Get, Constants.Google.UserInfoUrl);

        request.Headers.Authorization = new AuthenticationHeaderValue(Constants.Google.AuthScheme, accessToken);

        using var answered = await http.SendAsync(request);

        if (!IsAccepted(answered))
        {
            return null;
        }

        var person = await answered.Content.ReadFromJsonAsync<GoogleProfile>();

        if (person is not { Sub.Length: > 0, Email.Length: > 0, EmailVerified: true })
        {
            return null;
        }

        var ownsEmail = !string.IsNullOrEmpty(person.Hd)
            || person.Email.EndsWith(Constants.Google.MailDomain, StringComparison.OrdinalIgnoreCase);

        return new GoogleUser(person.Sub, person.Email, ownsEmail);
    }

    /// <summary>
    /// Whether Google accepted the token. A refused token is <c>false</c>; Google failing throws, so it isn't mistaken
    /// for a bad token.
    /// </summary>
    /// <param name="response">Google's answer.</param>
    private static bool IsAccepted(HttpResponseMessage response)
    {
        if (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Unauthorized)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();

        return true;
    }
}
