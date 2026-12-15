using DesignApp.Application.Objects;
using static DesignApp.Domain.Constants;

namespace DesignApp.Api.Responses;

/// <summary>What people think of a blog post.</summary>
/// <param name="Slug">The post's address name.</param>
/// <param name="Likes">How many liked it.</param>
/// <param name="Dislikes">How many disliked it.</param>
/// <param name="Mine">The asking user's own vote: <c>Like</c>, <c>Dislike</c> or <c>None</c> (also for a guest).</param>
public sealed record BlogPostVotesResponse(string Slug, int Likes, int Dislikes, Vote Mine)
{
    /// <summary>The response for a post's votes.</summary>
    /// <param name="votes">The votes.</param>
    public static BlogPostVotesResponse From(BlogPostVotes votes)
    {
        return new(votes.Slug, votes.Likes, votes.Dislikes, votes.Mine);
    }
}
