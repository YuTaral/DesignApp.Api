using DesignApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DesignApp.Infrastructure.Database;

/// <summary>Maps <see cref="Floor"/> to the <c>floors</c> table and its rooms to <c>floor_rooms</c>.</summary>
internal sealed class FloorConfiguration : IEntityTypeConfiguration<Floor>
{
    /// <summary>Configures the tables, their columns and indexes.</summary>
    /// <param name="builder">Builds the entity's mapping.</param>
    public void Configure(EntityTypeBuilder<Floor> builder)
    {
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Id).ValueGeneratedNever();
        builder.Property(f => f.OwnerId).HasMaxLength(Constants.Persistence.OwnerIdLength);
        builder.Property(f => f.Name).HasMaxLength(Domain.Constants.Floors.MaxNameLength);
        builder.Property<uint>(Constants.Persistence.Version).IsRowVersion();
        builder.HasIndex(f => new { f.OwnerId, f.CreatedAt });
        builder.HasOne<Design>().WithMany().HasForeignKey(f => f.DesignId).OnDelete(DeleteBehavior.Cascade);

        // A floor's places are part of it: loaded, saved and deleted with it.
        builder.OwnsMany(f => f.Rooms, rooms =>
        {
            rooms.ToTable(Constants.Persistence.Tables.FloorRooms);
            rooms.WithOwner().HasForeignKey("FloorId");
            rooms.HasKey("FloorId", nameof(FloorRoom.PlanId));
            // A room is on at most one floor, and deleting a room takes it off.
            rooms.HasIndex(r => r.PlanId).IsUnique();
            rooms.HasOne<RoomPlan>().WithMany().HasForeignKey(r => r.PlanId).OnDelete(DeleteBehavior.Cascade);
        });
        builder.Navigation(f => f.Rooms).HasField("_rooms").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
