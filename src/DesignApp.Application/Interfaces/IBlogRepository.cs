using DesignApp.Application.Objects;
using static DesignApp.Domain.Constants;

namespace DesignApp.Application.Interfaces;

/// <summary>Stores which blog posts each signed-in user has read, and what they think of them.</summary>
public interface IBlogRepository
{
    /// <summary>Lists the posts a user marked as read.</summary>
    /// <param name="userId">The account.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The posts' slugs.</returns>
    Task<IReadOnlyList<string>> ReadSlugsAsync(string userId, CancellationToken cancellationToken);

    /// <summary>Marks a post as read, or takes the mark back. Marking twice, or taking back a mark that is not there, changes nothing.</summary>
    /// <param name="userId">The account.</param>
    /// <param name="slug">The post's address name.</param>
    /// <param name="read">Whether it is read now.</param>
    /// <param name="now">When it is marked.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    Task SetReadAsync(string userId, string slug, bool read, DateTimeOffset now, CancellationToken cancellationToken);

    /// <summary>Counts the likes and dislikes of every post that has a vote.</summary>
    /// <param name="userId">The asking account, for its own votes; <c>null</c> for a guest.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>One entry per post with a vote, by slug.</returns>
    Task<IReadOnlyList<BlogPostVotes>> VotesAsync(string? userId, CancellationToken cancellationToken);

    /// <summary>Records a user's vote on a post, changing or taking back the one they had.</summary>
    /// <param name="userId">The account.</param>
    /// <param name="slug">The post's address name.</param>
    /// <param name="vote">A like, a dislike, or <see cref="Vote.None"/> to take the vote back.</param>
    /// <param name="now">When it is cast.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The post's votes now.</returns>
    Task<BlogPostVotes> SetVoteAsync(string userId, string slug, Vote vote, DateTimeOffset now, CancellationToken cancellationToken);
}
