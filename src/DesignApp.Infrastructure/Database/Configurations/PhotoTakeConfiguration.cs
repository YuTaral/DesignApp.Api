using DesignApp.Domain.Entities;
using DesignApp.Domain.Objects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DesignApp.Infrastructure.Database;

/// <summary>
/// Maps <see cref="PhotoTake"/> to the <c>photo_takes</c> table: one row per photo, so photos made at the same time
/// are added without touching their room's row; deleting the room deletes them.
/// </summary>
internal sealed class PhotoTakeConfiguration : IEntityTypeConfiguration<PhotoTake>
{
    /// <summary>Sets the key, column sizes, the style and palette as text, the cascade from the room and the room's index.</summary>
    /// <param name="builder">Configures the PhotoTake entity.</param>
    public void Configure(EntityTypeBuilder<PhotoTake> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).ValueGeneratedNever();
        builder.Property(t => t.Key).HasMaxLength(Constants.Persistence.StorageKeyLength);
        builder.Property(t => t.Note).HasMaxLength(Domain.Constants.Rooms.MaxTakeNoteLength);
        builder.Property(t => t.Style).HasConversion<string>().HasMaxLength(Constants.Persistence.EnumNameLength);
        builder.Property(t => t.Palette).HasConversion(p => p!.Write(), v => ReadPalette(v)).HasMaxLength(Constants.Persistence.PaletteLength);
        builder.HasOne<Room>().WithMany().HasForeignKey(t => t.RoomId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(t => new { t.RoomId, t.CreatedAt });
    }

    /// <summary>A stored palette, or <c>null</c> if it can't be read.</summary>
    /// <param name="value">The four colors, comma-separated.</param>
    private static PhotoPalette? ReadPalette(string value)
    {
        return PhotoPalette.TryRead(value, out var palette) ? palette : null;
    }
}
