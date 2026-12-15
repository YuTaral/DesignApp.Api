using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;

namespace DesignApp.Application.UseCases;

/// <summary>Lists what people think of the blog posts that have votes; anyone may ask, and a signed-in user also gets their own votes.</summary>
/// <param name="blog">The blog's store.</param>
/// <param name="currentUser">Who asks.</param>
public sealed class ListBlogVotes(IBlogRepository blog, ICurrentUser currentUser)
{
    /// <summary>Lists the votes.</summary>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>One entry for each post that has a vote.</returns>
    public async Task<IReadOnlyList<BlogPostVotes>> HandleAsync(CancellationToken cancellationToken)
    {
        var votes = await blog.VotesAsync(currentUser.IsSignedIn ? currentUser.Id : null, cancellationToken);

        return votes;
    }
}
