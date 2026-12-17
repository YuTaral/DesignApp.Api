using DesignApp.Application.Objects;
using static DesignApp.Domain.Constants;

namespace DesignApp.Api.Responses;

/// <summary>One public design or room in the gallery's list.</summary>
/// <param name="Kind">Whether it is a design or a room.</param>
/// <param name="Id">The design's or room's id.</param>
/// <param name="Title">Its name.</param>
/// <param name="Description">A design's description; empty for a room.</param>
/// <param name="RoomType">A room's type, when it has one.</param>
/// <param name="Count">A design's rooms, or a room's photos.</param>
/// <param name="CoverUrl">The cover photo; <c>null</c> for a design with no room.</param>
/// <param name="PublishedAt">When it was made public.</param>
/// <param name="Votes">Its likes and dislikes, and the asking user's own vote.</param>
/// <param name="Own">Whether the asking user shared it; false for a guest.</param>
public sealed record GalleryEntryResponse(
    GalleryKind Kind, Guid Id, string Title, string Description, RoomType? RoomType, int Count, string? CoverUrl, DateTimeOffset PublishedAt, GalleryVotesResponse Votes, bool Own)
{
    /// <summary>The response for an entry.</summary>
    /// <param name="entry">The entry.</param>
    public static GalleryEntryResponse From(GalleryEntry entry)
    {
        var cover = entry.CoverRoomId is { } room ? Constants.Routes.GalleryRoomPhotoUrl(room, entry.CoverSet) : null;

        return new(entry.Kind, entry.Id, entry.Title, entry.Description, entry.RoomType, entry.Count, cover, entry.PublishedAt, GalleryVotesResponse.From(entry.Votes), entry.Own);
    }
}
