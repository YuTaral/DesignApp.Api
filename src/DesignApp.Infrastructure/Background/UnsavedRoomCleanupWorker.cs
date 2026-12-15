using DesignApp.Application.Interfaces;
using DesignApp.Application.UseCases;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DesignApp.Infrastructure.Background;

/// <summary>
/// Every hour, deletes the uploads nobody saved to a design within
/// <see cref="Application.Constants.Rooms.UnsavedLifetime"/> (with their photos and outlines), and the built rooms
/// that got no photo in that time. It first runs a
/// minute after startup, so the API is up before it does any work.
/// </summary>
/// <param name="scopes">Creates a scope per pass, like a request.</param>
/// <param name="logger">Records what was deleted, and failures.</param>
internal sealed partial class UnsavedRoomCleanupWorker(IServiceScopeFactory scopes, ILogger<UnsavedRoomCleanupWorker> logger) : BackgroundService
{
    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(Constants.Workers.CleanupFirstRunDelay, stoppingToken);
            using var timer = new PeriodicTimer(Constants.Workers.CleanupInterval);

            do
            {
                await RunOnceAsync(stoppingToken);
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // The API is stopping.
        }
    }

    /// <summary>Deletes expired unsaved uploads and unphotographed rooms, a batch at a time until none are left.</summary>
    /// <param name="cancellationToken">Cancels the work.</param>
    internal async Task RunOnceAsync(CancellationToken cancellationToken)
    {
        try
        {
            await DeleteUploadsAsync(cancellationToken);
            await DeleteUnfinishedPlansAsync(cancellationToken);
            await DeleteOldLogsAsync(cancellationToken);
        }
        catch (Exception error) when (!cancellationToken.IsCancellationRequested)
        {
            LogFailed(error);
        }
    }

    private async Task DeleteUploadsAsync(CancellationToken cancellationToken)
    {
        int deleted;

        do
        {
            await using var scope = scopes.CreateAsyncScope();

            deleted = await scope.ServiceProvider.GetRequiredService<DeleteUnsavedRooms>().HandleAsync(cancellationToken);

            if (deleted > 0)
            {
                LogDeleted(deleted);
            }
        }
        while (deleted == Application.Constants.Rooms.CleanupBatchSize);
    }

    private async Task DeleteUnfinishedPlansAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();

        var deleted = await scope.ServiceProvider.GetRequiredService<DeleteUnfinishedPlans>().HandleAsync(cancellationToken);

        if (deleted > 0)
        {
            LogDeletedPlans(deleted);
        }
    }

    private async Task DeleteOldLogsAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();

        var clock = scope.ServiceProvider.GetRequiredService<TimeProvider>();
        var deleted = await scope.ServiceProvider.GetRequiredService<ISystemLog>().DeleteOlderThanAsync(clock.GetUtcNow().AddDays(-Domain.Constants.SystemLogs.RetentionDays), cancellationToken);

        if (deleted > 0)
        {
            LogDeletedLogs(deleted);
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Deleted {Count} system log entries past their retention")]
    private partial void LogDeletedLogs(int count);

    [LoggerMessage(Level = LogLevel.Information, Message = "Deleted {Count} uploads that were never saved to a design")]
    private partial void LogDeleted(int count);

    [LoggerMessage(Level = LogLevel.Information, Message = "Deleted {Count} built rooms that never got a photo")]
    private partial void LogDeletedPlans(int count);

    [LoggerMessage(Level = LogLevel.Error, Message = "Deleting unsaved uploads failed; trying again in an hour")]
    private partial void LogFailed(Exception error);
}
