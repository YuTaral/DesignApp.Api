using static DesignApp.Domain.Constants;

namespace DesignApp.Domain.Entities;

/// <summary>One signed-in user's like or dislike of a public design or room. A user has at most one per item.</summary>
public sealed class GalleryVote
{
    /// <summary>The vote's id (a time-ordered UUID v7).</summary>
    public Guid Id { get; private set; }
    /// <summary>The account that voted.</summary>
    public string UserId { get; private set; } = "";
    /// <summary>Whether the item is a design or a room.</summary>
    public GalleryKind Kind { get; private set; }
    /// <summary>The design's or room's id.</summary>
    public Guid TargetId { get; private set; }
    /// <summary>What the user thinks of it: a like or a dislike.</summary>
    public Vote Value { get; private set; }
    /// <summary>When it was last changed.</summary>
    public DateTimeOffset UpdatedAt { get; private set; }

    private GalleryVote() { } // for EF Core

    /// <summary>A new vote.</summary>
    /// <param name="id">The vote's id.</param>
    /// <param name="userId">The account that votes.</param>
    /// <param name="kind">Whether the item is a design or a room.</param>
    /// <param name="targetId">The item's id.</param>
    /// <param name="value">A like or a dislike.</param>
    /// <param name="now">When it is cast.</param>
    public static GalleryVote Create(Guid id, string userId, GalleryKind kind, Guid targetId, Vote value, DateTimeOffset now)
    {
        return new GalleryVote { Id = id, UserId = userId, Kind = kind, TargetId = targetId, Value = value, UpdatedAt = now };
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
