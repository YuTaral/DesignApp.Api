using DesignApp.Application.Objects;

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
}
