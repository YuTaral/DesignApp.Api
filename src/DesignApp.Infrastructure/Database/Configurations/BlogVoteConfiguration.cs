using DesignApp.Domain.Entities;
using DesignApp.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DesignApp.Infrastructure.Database;

/// <summary>
/// Maps <see cref="BlogVote"/> to the <c>blog_votes</c> table: one row per user and post, so a vote is changed in place;
/// the votes of a deleted account go with it.
/// </summary>
internal sealed class BlogVoteConfiguration : IEntityTypeConfiguration<BlogVote>
{
    /// <summary>Sets the key, the columns, the one-vote-per-user-and-post index and the post's index for counting.</summary>
    /// <param name="builder">Configures the BlogVote entity.</param>
    public void Configure(EntityTypeBuilder<BlogVote> builder)
    {
        builder.HasKey(v => v.Id);
        builder.Property(v => v.Id).ValueGeneratedNever();
        builder.Property(v => v.UserId).HasMaxLength(Constants.Persistence.OwnerIdLength);
        builder.Property(v => v.Slug).HasMaxLength(Application.Constants.Blog.SlugMaxLength);
        builder.Property(v => v.Value).HasConversion<string>().HasMaxLength(Constants.Persistence.EnumNameLength);
        builder.HasOne<AppUser>().WithMany().HasForeignKey(v => v.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(v => new { v.UserId, v.Slug }).IsUnique();
        builder.HasIndex(v => v.Slug);
    }
}
