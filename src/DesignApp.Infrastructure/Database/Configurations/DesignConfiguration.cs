using DesignApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DesignApp.Infrastructure.Database;

/// <summary>Maps <see cref="Design"/> to the <c>designs</c> table and its rooms to <c>design_rooms</c>.</summary>
internal sealed class DesignConfiguration : IEntityTypeConfiguration<Design>
{
    /// <summary>Configures the tables, their columns and indexes.</summary>
    /// <param name="builder">Builds the entity's mapping.</param>
    public void Configure(EntityTypeBuilder<Design> builder)
    {
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).ValueGeneratedNever();
        builder.Property(d => d.OwnerId).HasMaxLength(Constants.Persistence.OwnerIdLength);
        builder.Property(d => d.Name).HasMaxLength(Domain.Constants.Designs.MaxNameLength);
        builder.Property(d => d.Description).HasMaxLength(Domain.Constants.Designs.MaxDescriptionLength);
        builder.Property<uint>(Constants.Persistence.Version).IsRowVersion();
        builder.HasIndex(d => new { d.OwnerId, d.CreatedAt });
        builder.HasIndex(d => new { d.IsPublic, d.PublishedAt });

        // The gallery's text search (ILIKE '%text%') uses trigram indexes.
        builder.HasIndex(d => d.Name).HasMethod(Constants.Persistence.TrigramMethod).HasOperators(Constants.Persistence.TrigramOperators);
        builder.HasIndex(d => d.Description).HasMethod(Constants.Persistence.TrigramMethod).HasOperators(Constants.Persistence.TrigramOperators);

        // A design's rooms are part of it: loaded, saved and deleted with it.
        builder.OwnsMany(d => d.Rooms, rooms =>
        {
            rooms.ToTable(Constants.Persistence.Tables.DesignRooms);
            rooms.WithOwner().HasForeignKey("DesignId");
            rooms.HasKey("DesignId", nameof(DesignRoom.RoomId));
            // A room is in at most one design, and deleting a room takes it out of its design.
            rooms.HasIndex(r => r.RoomId).IsUnique();
            rooms.HasOne<Room>().WithMany().HasForeignKey(r => r.RoomId).OnDelete(DeleteBehavior.Cascade);
        });
        builder.Navigation(d => d.Rooms).HasField("_rooms").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
