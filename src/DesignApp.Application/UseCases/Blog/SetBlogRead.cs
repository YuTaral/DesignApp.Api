using System.Text.RegularExpressions;
using DesignApp.Application.Interfaces;

namespace DesignApp.Application.UseCases;

/// <summary>Marks a blog post as read for the signed-in user, or takes the mark back.</summary>
/// <param name="blog">The blog's store.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="clock">The time source.</param>
public sealed partial class SetBlogRead(IBlogRepository blog, ICurrentUser currentUser, TimeProvider clock)
{
    [GeneratedRegex(Constants.Blog.SlugPattern)]
    private static partial Regex SlugShape();

    /// <summary>Records the mark.</summary>
    /// <param name="slug">The post's address name.</param>
    /// <param name="read">Whether the post is read.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns><c>false</c> when the slug can't be a post's (too long or not lower-case words and dashes); nothing is stored then.</returns>
    public async Task<bool> HandleAsync(string slug, bool read, CancellationToken cancellationToken)
    {
        if (slug.Length > Constants.Blog.SlugMaxLength || !SlugShape().IsMatch(slug))
        {
            return false;
        }

        await blog.SetReadAsync(currentUser.Id, slug, read, clock.GetUtcNow(), cancellationToken);

        return true;
    }
}
