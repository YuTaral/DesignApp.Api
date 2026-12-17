using static DesignApp.Domain.Constants;

namespace DesignApp.Application.Objects;

/// <summary>One public design or room in the gallery's list.</summary>
/// <param name="Kind">Whether it is a design or a room.</param>
/// <param name="Id">The design's or room's id.</param>
/// <param name="Title">The design's name, or the room's plan name.</param>
/// <param name="Description">The design's description; empty for a room.</param>
/// <param name="RoomType">A room's type; <c>null</c> for a design, or a room with no plan.</param>
/// <param name="Count">A design's rooms, or a room's photos.</param>
/// <param name="CoverRoomId">The room whose photo is the entry's cover; <c>null</c> for a design with no room.</param>
/// <param name="CoverSet">That room's photo set, which changes when its photo does.</param>
/// <param name="PublishedAt">When it was made public.</param>
/// <param name="Votes">What people think of it.</param>
/// <param name="Own">Whether the asking user shared it.</param>
public sealed record GalleryEntry(
    GalleryKind Kind, Guid Id, string Title, string Description, RoomType? RoomType, int Count, Guid? CoverRoomId, Guid? CoverSet, DateTimeOffset PublishedAt, GalleryVotes Votes, bool Own);
