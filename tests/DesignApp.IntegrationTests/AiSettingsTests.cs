using DesignApp.Infrastructure.Ai;
using DesignApp.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using AiDefaults = DesignApp.Infrastructure.Constants.Ai.Defaults;

namespace DesignApp.IntegrationTests;

/// <summary>
/// The AI settings live in the one-row ai_settings table: the migration seeds today's values,
/// and an edit to the row applies to the next read without a restart.
/// </summary>
/// <param name="factory">The API on its own database.</param>
public class AiSettingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task The_migration_seeds_the_built_in_defaults()
    {
        var settings = await StoreAsync();

        Assert.Equal(AiDefaults.ImageEndpoint, settings.ImageEndpoint);
    }

    [Fact]
    public async Task An_edit_to_the_row_applies_to_the_next_read()
    {
        try
        {
            await UpdateAsync("update ai_settings set image_endpoint = 'https://queue.fal.run/other/model'");

            var settings = await StoreAsync();

            Assert.Equal("https://queue.fal.run/other/model", settings.ImageEndpoint);
        }
        finally
        {
            await ResetAsync();
        }
    }

    [Fact]
    public async Task Unusable_values_stop_the_run_with_the_reason()
    {
        try
        {
            await UpdateAsync("update ai_settings set image_endpoint = 'http://example.com'");

            var error = await Assert.ThrowsAsync<InvalidOperationException>(StoreAsync);

            Assert.Contains("ImageEndpoint", error.Message, StringComparison.Ordinal);
        }
        finally
        {
            await ResetAsync();
        }
    }

    [Fact]
    public async Task The_table_holds_only_one_row()
    {
        await Assert.ThrowsAnyAsync<DbUpdateException>(async () =>
        {
            await using var scope = factory.Services.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            db.AiSettings.Add(new AiSettings { Id = 2 });
            await db.SaveChangesAsync();
        });
    }

    /// <summary>Reads the settings the way the AI providers do.</summary>
    private Task<AiSettings> StoreAsync()
    {
        return factory.Services.GetRequiredService<IAiSettingsStore>().GetAsync(CancellationToken.None);
    }

    /// <summary>Changes the row the way someone in pgAdmin would.</summary>
    /// <param name="sql">The update.</param>
    private async Task UpdateAsync(string sql)
    {
        await using var scope = factory.Services.CreateAsyncScope();

        await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.ExecuteSqlRawAsync(sql);
    }

    /// <summary>Puts the defaults back for the other tests in this class.</summary>
    private async Task ResetAsync()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var row = await db.AiSettings.SingleAsync();

        db.Entry(row).CurrentValues.SetValues(new AiSettings());
        await db.SaveChangesAsync();
    }
}
