using static DesignApp.Domain.Constants;

namespace DesignApp.Domain.Entities;

/// <summary>One signed-in user's like or dislike of a blog post, known by its slug. A user has at most one per post.</summary>
public sealed class BlogVote
{
    /// <summary>The vote's id (a time-ordered UUID v7).</summary>
    public Guid Id { get; private set; }
    /// <summary>The account that voted.</summary>
    public string UserId { get; private set; } = "";
    /// <summary>The post's address name.</summary>
    public string Slug { get; private set; } = "";
    /// <summary>A like or a dislike.</summary>
    public Vote Value { get; private set; }
    /// <summary>When it was last changed.</summary>
    public DateTimeOffset UpdatedAt { get; private set; }

    private BlogVote() { } // for EF Core

    /// <summary>A new vote.</summary>
    /// <param name="id">The vote's id.</param>
    /// <param name="userId">The account that votes.</param>
    /// <param name="slug">The post's address name.</param>
    /// <param name="value">A like or a dislike.</param>
    /// <param name="now">When it is cast.</param>
    public static BlogVote Create(Guid id, string userId, string slug, Vote value, DateTimeOffset now)
    {
        return new BlogVote { Id = id, UserId = userId, Slug = slug, Value = value, UpdatedAt = now };
    }

    /// <summary>Changes the vote, from a like to a dislike or back.</summary>
    /// <param name="value">A like or a dislike.</param>
    /// <param name="now">When it is changed.</param>
    public void Change(Vote value, DateTimeOffset now)
    {
        Value = value;
        UpdatedAt = now;
    }
}
