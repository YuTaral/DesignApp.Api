using DesignApp.Application.Interfaces;

namespace DesignApp.Application.UseCases;

/// <summary>Lists the blog posts the signed-in user has marked as read.</summary>
/// <param name="blog">The blog's store.</param>
/// <param name="currentUser">The signed-in user.</param>
public sealed class ListBlogReads(IBlogRepository blog, ICurrentUser currentUser)
{
    /// <summary>Lists the marks.</summary>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The posts' slugs.</returns>
    public async Task<IReadOnlyList<string>> HandleAsync(CancellationToken cancellationToken)
    {
        var slugs = await blog.ReadSlugsAsync(currentUser.Id, cancellationToken);

        return slugs;
    }
}
