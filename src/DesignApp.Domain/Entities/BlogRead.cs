namespace DesignApp.Domain.Entities;

/// <summary>A blog post one signed-in user marked as read. The posts are files of the web app, so a post is known by its slug.</summary>
public sealed class BlogRead
{
    /// <summary>The mark's id (a time-ordered UUID v7).</summary>
    public Guid Id { get; private set; }
    /// <summary>The account that read the post.</summary>
    public string UserId { get; private set; } = "";
    /// <summary>The post's address name, such as <c>plan-a-room-in-3d</c>.</summary>
    public string Slug { get; private set; } = "";
    /// <summary>When it was marked as read.</summary>
    public DateTimeOffset ReadAt { get; private set; }

    private BlogRead() { } // for EF Core

    /// <summary>A new mark.</summary>
    /// <param name="id">The mark's id.</param>
    /// <param name="userId">The account that read the post.</param>
    /// <param name="slug">The post's address name.</param>
    /// <param name="now">When it is marked.</param>
    public static BlogRead Create(Guid id, string userId, string slug, DateTimeOffset now)
    {
        return new BlogRead { Id = id, UserId = userId, Slug = slug, ReadAt = now };
    }
}
