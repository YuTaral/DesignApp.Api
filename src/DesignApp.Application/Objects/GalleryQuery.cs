using static DesignApp.Domain.Constants;

namespace DesignApp.Application.Objects;

/// <summary>What a visitor asked the gallery for: a search text and filters, in an order, one page at a time.</summary>
/// <param name="Search">Text the title or description must contain; empty for any.</param>
/// <param name="Kind">Only designs or only rooms; <c>null</c> for both.</param>
/// <param name="RoomType">Only designs holding a room of this type, or rooms of it; <c>null</c> for any.</param>
/// <param name="Sort">The order of the entries.</param>
/// <param name="Page">The page, from 1; its size is <see cref="Constants.Gallery.PageSize"/>.</param>
/// <param name="UserId">The signed-in user asking, to tell them their own votes; <c>null</c> for a guest.</param>
public sealed record GalleryQuery(string Search, GalleryKind? Kind, RoomType? RoomType, GallerySort Sort, int Page, string? UserId = null);
