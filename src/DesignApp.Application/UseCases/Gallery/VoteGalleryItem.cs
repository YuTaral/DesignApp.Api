using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using static DesignApp.Domain.Constants;

namespace DesignApp.Application.UseCases;

/// <summary>Likes or dislikes a public design or room for the signed-in user, or takes their vote back.</summary>
/// <param name="gallery">The gallery's store.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="clock">The time source.</param>
public sealed class VoteGalleryItem(IGalleryRepository gallery, ICurrentUser currentUser, TimeProvider clock)
{
    /// <summary>Records the user's vote.</summary>
    /// <param name="kind">Whether the item is a design or a room.</param>
    /// <param name="id">The item's id.</param>
    /// <param name="vote">A like, a dislike, or <see cref="Vote.None"/> to take the vote back.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The item's votes now; <c>null</c> when it is not public (or does not exist).</returns>
    public async Task<GalleryVotes?> HandleAsync(GalleryKind kind, Guid id, Vote vote, CancellationToken cancellationToken)
    {
        var votes = await gallery.SetVoteAsync(kind, id, currentUser.Id, vote, clock.GetUtcNow(), cancellationToken);

        return votes;
    }
}
