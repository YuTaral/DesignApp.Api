using DesignApp.Domain.Entities;
using DesignApp.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DesignApp.Infrastructure.Database;

/// <summary>
/// Maps <see cref="GalleryVote"/> to the <c>gallery_votes</c> table: one row per user and item, so a user's vote is
/// changed in place; the votes of a deleted account go with it.
/// </summary>
internal sealed class GalleryVoteConfiguration : IEntityTypeConfiguration<GalleryVote>
{
    /// <summary>Sets the key, the enum columns, the one-vote-per-user index and the item's index for counting.</summary>
    /// <param name="builder">Configures the GalleryVote entity.</param>
    public void Configure(EntityTypeBuilder<GalleryVote> builder)
    {
        builder.HasKey(v => v.Id);
        builder.Property(v => v.Id).ValueGeneratedNever();
        builder.Property(v => v.UserId).HasMaxLength(Constants.Persistence.OwnerIdLength);
        builder.Property(v => v.Kind).HasConversion<string>().HasMaxLength(Constants.Persistence.EnumNameLength);
        builder.Property(v => v.Value).HasConversion<string>().HasMaxLength(Constants.Persistence.EnumNameLength);
        builder.HasOne<AppUser>().WithMany().HasForeignKey(v => v.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(v => new { v.UserId, v.Kind, v.TargetId }).IsUnique();
        builder.HasIndex(v => new { v.Kind, v.TargetId });
    }
}
