using DesignApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static DesignApp.Domain.Constants;

namespace DesignApp.Infrastructure.Database;

/// <summary>Maps <see cref="SystemLog"/> to the <c>system_logs</c> table, indexed by time for browsing and cleanup.</summary>
internal sealed class SystemLogConfiguration : IEntityTypeConfiguration<SystemLog>
{
    /// <summary>Sets the key, the column sizes and the time index.</summary>
    /// <param name="builder">Configures the SystemLog entity.</param>
    public void Configure(EntityTypeBuilder<SystemLog> builder)
    {
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).ValueGeneratedNever();
        builder.Property(l => l.Level).HasConversion<string>().HasMaxLength(Constants.Persistence.EnumNameLength);
        builder.Property(l => l.Source).HasMaxLength(SystemLogs.MaxSourceLength);
        builder.Property(l => l.Message).HasMaxLength(SystemLogs.MaxMessageLength);
        builder.Property(l => l.Details).HasMaxLength(SystemLogs.MaxDetailsLength);
        builder.Property(l => l.Method).HasMaxLength(SystemLogs.MaxShortLength);
        builder.Property(l => l.Path).HasMaxLength(SystemLogs.MaxPathLength);
        builder.Property(l => l.UserId).HasMaxLength(SystemLogs.MaxUserIdLength);
        builder.Property(l => l.TraceId).HasMaxLength(SystemLogs.MaxShortLength);
        builder.HasIndex(l => l.CreatedAt);
    }
}
