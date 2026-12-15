using DesignApp.Application.Objects;
using static DesignApp.Domain.Constants;

namespace DesignApp.Api.Responses;

/// <summary>What people think of a public design or room.</summary>
/// <param name="Likes">How many liked it.</param>
/// <param name="Dislikes">How many disliked it.</param>
/// <param name="Mine">The asking user's own vote: <c>Like</c>, <c>Dislike</c> or <c>None</c> (also for a guest).</param>
public sealed record GalleryVotesResponse(int Likes, int Dislikes, Vote Mine)
{
    /// <summary>The response for a count of votes.</summary>
    /// <param name="votes">The votes.</param>
    public static GalleryVotesResponse From(GalleryVotes votes)
    {
        return new(votes.Likes, votes.Dislikes, votes.Mine);
    }
}
