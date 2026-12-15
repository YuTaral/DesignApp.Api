using static DesignApp.Domain.Constants;

namespace DesignApp.Application.Objects;

/// <summary>What people think of a public design or room.</summary>
/// <param name="Likes">How many liked it.</param>
/// <param name="Dislikes">How many disliked it.</param>
/// <param name="Mine">The asking user's own vote; <see cref="Vote.None"/> for a guest or no vote.</param>
public sealed record GalleryVotes(int Likes, int Dislikes, Vote Mine)
{
    /// <summary>No votes at all.</summary>
    public static GalleryVotes None { get; } = new(0, 0, Vote.None);
}
