using DesignApp.Domain.Entities;
using DesignApp.Domain.Objects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DesignApp.Infrastructure.Database;

/// <summary>Maps <see cref="Room"/> to the <c>rooms</c> table.</summary>
internal sealed class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    /// <summary>Sets keys, column sizes, the jsonb panorama column and the owner index.</summary>
    /// <param name="builder">Configures the Room entity.</param>
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();
        builder.Property(r => r.OwnerId).HasMaxLength(Constants.Persistence.OwnerIdLength);
        builder.Property(r => r.PhotoKey).HasMaxLength(Constants.Persistence.StorageKeyLength);
        builder.Property(r => r.AiMode).HasConversion<string>().HasMaxLength(Constants.Persistence.AiModeLength);
        builder.Property(r => r.LibraryRoom).HasMaxLength(Constants.Persistence.LibraryRoomLength);

        // Postgres's xmin system column as an optimistic-concurrency token: if two requests ever
        // change the same room, the second save fails instead of silently overwriting the first.
        builder.Property<uint>(Constants.Persistence.Version).IsRowVersion();

        // The 360-degree photo, if any: read and written with the room.
        builder.Property(r => r.Panorama)
            .HasColumnType(Constants.Persistence.Json)
            .HasConversion(OptionalJson<Panorama>.Converter);

        builder.HasIndex(r => new { r.OwnerId, r.CreatedAt });
        builder.HasIndex(r => new { r.IsPublic, r.PublishedAt });

        // The plan's rooms (the builder and photos pages), and the cleanup of unsaved rooms by age.
        builder.HasIndex(r => r.PlanId);
        builder.HasIndex(r => r.CreatedAt);
    }
}
