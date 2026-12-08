using System.Collections.Concurrent;

namespace DesignApp.Api.Services;

/// <summary>
/// Lets each account get one reset email a minute, however many browsers ask. Kept in memory: a restart or a second
/// server only means a wait can be skipped once.
/// </summary>
internal sealed class ResetEmailCooldown
{
    private readonly ConcurrentDictionary<string, DateTimeOffset> _waits = new();

    /// <summary>Starts the account's wait, unless one is still running.</summary>
    /// <param name="userId">The account.</param>
    /// <returns>Whether an email may be sent now.</returns>
    public bool TryStart(string userId)
    {
        var now = DateTimeOffset.UtcNow;
        var until = now + Constants.Accounts.ResetEmailCooldown;

        foreach (var ended in _waits.Where(wait => wait.Value <= now))
        {
            _waits.TryRemove(ended);
        }

        return _waits.TryAdd(userId, until);
    }

    /// <summary>Ends the wait early, when the email couldn't be sent.</summary>
    /// <param name="userId">The account.</param>
    public void End(string userId)
    {
        _waits.TryRemove(userId, out _);
    }
}
