using System.Text.RegularExpressions;
using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using static DesignApp.Domain.Constants;

namespace DesignApp.Application.UseCases;

/// <summary>Likes or dislikes a blog post for the signed-in user, or takes their vote back.</summary>
/// <param name="blog">The blog's store.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="clock">The time source.</param>
public sealed partial class VoteBlogPost(IBlogRepository blog, ICurrentUser currentUser, TimeProvider clock)
{
    [GeneratedRegex(Constants.Blog.SlugPattern)]
    private static partial Regex SlugShape();

    /// <summary>Records the vote.</summary>
    /// <param name="slug">The post's address name.</param>
    /// <param name="vote">A like, a dislike, or <see cref="Vote.None"/> to take the vote back.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The post's votes now; <c>null</c> when the slug can't be a post's (nothing is stored then).</returns>
    public async Task<BlogPostVotes?> HandleAsync(string slug, Vote vote, CancellationToken cancellationToken)
    {
        if (slug.Length > Constants.Blog.SlugMaxLength || !SlugShape().IsMatch(slug))
        {
            return null;
        }

        var votes = await blog.SetVoteAsync(currentUser.Id, slug, vote, clock.GetUtcNow(), cancellationToken);

        return votes;
    }
}
