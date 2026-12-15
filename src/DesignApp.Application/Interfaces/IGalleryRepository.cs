using DesignApp.Application.Objects;
using static DesignApp.Domain.Constants;

namespace DesignApp.Application.Interfaces;

/// <summary>Reads what users made public: the gallery's list, and one public design or room.</summary>
public interface IGalleryRepository
{
    /// <summary>Lists the public designs and rooms that match, one page.</summary>
    /// <param name="query">The search, filters, order and page.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The page; empty when the page is past the last.</returns>
    Task<GalleryPage> SearchAsync(GalleryQuery query, CancellationToken cancellationToken);

    /// <summary>Finds a public design.</summary>
    /// <param name="id">The design.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The design with its rooms, or <c>null</c> when it isn't public or doesn't exist.</returns>
    Task<GalleryDesign?> FindDesignAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Finds a room anyone may see: a public room, or one of a public design.</summary>
    /// <param name="id">The room.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The room with its photos, or <c>null</c> when it isn't visible or doesn't exist.</returns>
    Task<GalleryRoom?> FindRoomAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Counts the likes and dislikes of a design or room.</summary>
    /// <param name="kind">Whether it is a design or a room.</param>
    /// <param name="id">Its id.</param>
    /// <param name="userId">The signed-in user asking, to tell their own vote; <c>null</c> for a guest.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    Task<GalleryVotes> VotesAsync(GalleryKind kind, Guid id, string? userId, CancellationToken cancellationToken);

    /// <summary>Records a user's vote on a public design or room, replacing their earlier one.</summary>
    /// <param name="kind">Whether it is a design or a room.</param>
    /// <param name="id">Its id.</param>
    /// <param name="userId">The account voting.</param>
    /// <param name="vote">A like, a dislike, or <see cref="Vote.None"/> to take the vote back.</param>
    /// <param name="now">When it is cast.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>Its votes now; <c>null</c> when it is not public or does not exist.</returns>
    Task<GalleryVotes?> SetVoteAsync(GalleryKind kind, Guid id, string userId, Vote vote, DateTimeOffset now, CancellationToken cancellationToken);
}
