using System.Collections.Concurrent;
using DesignApp.Infrastructure.Identity;

namespace DesignApp.IntegrationTests;

/// <summary>Stands in for Google: only the tokens a test handed out are valid.</summary>
public sealed class FakeGoogleTokenVerifier : IGoogleTokenVerifier
{
    private readonly ConcurrentDictionary<string, GoogleUser> _users = new();

    /// <summary>A token that signs the person in.</summary>
    /// <param name="user">Who Google would say it is.</param>
    public string Add(GoogleUser user)
    {
        var credential = Guid.NewGuid().ToString("N");

        _users[credential] = user;

        return credential;
    }

    /// <inheritdoc />
    public Task<GoogleUser?> VerifyAsync(string accessToken)
    {
        return Task.FromResult(_users.GetValueOrDefault(accessToken));
    }
}
