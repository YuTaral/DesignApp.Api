using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using static DesignApp.Domain.Constants;

namespace DesignApp.Application.UseCases;

/// <summary>Lists the public designs and rooms for anyone to browse.</summary>
/// <param name="gallery">Reads the public entries.</param>
/// <param name="currentUser">Who is browsing, to tell a signed-in user their own votes.</param>
public sealed class BrowseGallery(IGalleryRepository gallery, ICurrentUser currentUser)
{
    /// <summary>Lists one page of the matches.</summary>
    /// <param name="search">Text the title or description must contain; trimmed, and cut at <see cref="Constants.Gallery.MaxSearchLength"/>.</param>
    /// <param name="kind">Only designs or only rooms; <c>null</c> for both.</param>
    /// <param name="roomType">Only this room type; <c>null</c> for any.</param>
    /// <param name="sort">The order.</param>
    /// <param name="page">The page, from 1; a smaller number means the first, and a larger one than <see cref="Constants.Gallery.MaxPage"/> the last allowed.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The page.</returns>
    public async Task<GalleryPage> HandleAsync(
        string? search, GalleryKind? kind, RoomType? roomType, GallerySort sort, int page, CancellationToken cancellationToken)
    {
        var text = (search ?? "").Trim();
        var cut = text.Length > Constants.Gallery.MaxSearchLength ? text[..Constants.Gallery.MaxSearchLength] : text;
        var query = new GalleryQuery(cut, kind, roomType, sort, Math.Clamp(page, 1, Constants.Gallery.MaxPage), currentUser.IsSignedIn ? currentUser.Id : null);
        var result = await gallery.SearchAsync(query, cancellationToken);

        return result;
    }
}
