using System.Net;
using System.Net.Http.Json;
using DesignApp.Domain.Entities;
using DesignApp.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static DesignApp.Domain.Constants;

namespace DesignApp.IntegrationTests;

/// <summary>The global exception handler writes the exceptions requests throw into the system_logs table.</summary>
/// <param name="factory">The API on its own database.</param>
public class SystemLogTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task A_broken_rule_answers_400_and_leaves_a_warning_in_the_log()
    {
        using var browser = factory.CreateClient();
        var before = DateTimeOffset.UtcNow.AddSeconds(-1);

        using var response = await browser.PostAsJsonAsync("/api/plans", new { roomType = "LivingRoom" });
        var entry = await LatestAsync("/api/plans", before);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotNull(entry);
        Assert.Equal((SystemLogLevel.Warning, "POST", 400), (entry.Level, entry.Method, entry.StatusCode));
        Assert.Contains("DomainException", entry.Source);
        Assert.False(string.IsNullOrWhiteSpace(entry.TraceId));
    }

    [Fact]
    public async Task Entries_past_their_retention_are_deleted_and_newer_ones_kept()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var now = DateTimeOffset.UtcNow;
        var old = SystemLog.Create(SystemLogLevel.Error, "Old", "old", "", "GET", "/old-entry", 500, null, "t", now.AddDays(-40));
        var recent = SystemLog.Create(SystemLogLevel.Error, "Recent", "recent", "", "GET", "/recent-entry", 500, null, "t", now);
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        db.SystemLogs.AddRange(old, recent);
        await db.SaveChangesAsync();

        await scope.ServiceProvider.GetRequiredService<DesignApp.Application.Interfaces.ISystemLog>().DeleteOlderThanAsync(now.AddDays(-SystemLogs.RetentionDays), CancellationToken.None);

        Assert.False(await db.SystemLogs.AnyAsync(l => l.Id == old.Id));
        Assert.True(await db.SystemLogs.AnyAsync(l => l.Id == recent.Id));
    }

    [Fact]
    public void Long_text_is_cut_to_fit_instead_of_refused()
    {
        var entry = SystemLog.Create(SystemLogLevel.Error, new string('s', 999), new string('m', 5000), new string('d', 20000), "GET", new string('p', 999), 500, null, new string('t', 999), DateTimeOffset.UtcNow);

        Assert.Equal((SystemLogs.MaxSourceLength, SystemLogs.MaxMessageLength, SystemLogs.MaxDetailsLength, SystemLogs.MaxPathLength, SystemLogs.MaxShortLength),
            (entry.Source.Length, entry.Message.Length, entry.Details.Length, entry.Path.Length, entry.TraceId.Length));
    }

    /// <summary>The newest entry for a path made since a moment.</summary>
    /// <param name="path">The request path.</param>
    /// <param name="since">The earliest time.</param>
    private async Task<SystemLog?> LatestAsync(string path, DateTimeOffset since)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var entry = await db.SystemLogs.AsNoTracking().Where(l => l.Path == path && l.CreatedAt >= since).OrderByDescending(l => l.CreatedAt).FirstOrDefaultAsync();

        return entry;
    }
}
