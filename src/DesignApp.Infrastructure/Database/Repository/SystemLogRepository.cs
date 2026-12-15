using DesignApp.Application.Interfaces;
using DesignApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DesignApp.Infrastructure.Database;

/// <summary>
/// The system log in the database. It lives for the whole app and uses its own scope (so its own database context) per
/// call: the request's context may be the very thing that failed, with changes it can't save.
/// </summary>
/// <param name="scopes">Creates the scope for each call.</param>
/// <param name="logger">Where a failure to write is reported.</param>
internal sealed partial class SystemLogRepository(IServiceScopeFactory scopes, ILogger<SystemLogRepository> logger) : ISystemLog
{
    /// <inheritdoc/>
    public async Task WriteAsync(SystemLog entry, CancellationToken cancellationToken)
    {
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            db.SystemLogs.Add(entry);
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (Exception error)
        {
            LogWriteFailed(error);
        }
    }

    /// <inheritdoc/>
    public async Task<int> DeleteOlderThanAsync(DateTimeOffset before, CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var deleted = await db.SystemLogs.Where(l => l.CreatedAt < before).ExecuteDeleteAsync(cancellationToken);

        return deleted;
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Writing to the system log failed")]
    private partial void LogWriteFailed(Exception error);
}
