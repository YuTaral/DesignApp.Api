using DesignApp.Domain.Entities;
using DesignApp.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DesignApp.Infrastructure.Database;

/// <summary>
/// Maps <see cref="BlogRead"/> to the <c>blog_reads</c> table: one row per user and post, so a post is marked once;
/// the marks of a deleted account go with it.
/// </summary>
internal sealed class BlogReadConfiguration : IEntityTypeConfiguration<BlogRead>
{
    /// <summary>Sets the key, the slug's length and the one-mark-per-user-and-post index (which also serves a user's list).</summary>
    /// <param name="builder">Configures the BlogRead entity.</param>
    public void Configure(EntityTypeBuilder<BlogRead> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();
        builder.Property(r => r.UserId).HasMaxLength(Constants.Persistence.OwnerIdLength);
        builder.Property(r => r.Slug).HasMaxLength(Application.Constants.Blog.SlugMaxLength);
        builder.HasOne<AppUser>().WithMany().HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(r => new { r.UserId, r.Slug }).IsUnique();
    }
}
