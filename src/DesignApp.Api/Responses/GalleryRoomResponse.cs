using DesignApp.Application.Objects;
using static DesignApp.Domain.Constants;

namespace DesignApp.Api.Responses;

/// <summary>A room whose photos anyone may see.</summary>
/// <param name="Id">The room's id.</param>
/// <param name="Title">Its name.</param>
/// <param name="RoomType">Its type, when it has one.</param>
/// <param name="Photos">Its photos, the room's own photo when it has no others.</param>
/// <param name="Votes">Its likes and dislikes, and the asking user's own vote; <c>null</c> for a room listed inside a design.</param>
/// <param name="Size">The room's size from its plan; <c>null</c> for a room made from an uploaded photo.</param>
public sealed record GalleryRoomResponse(Guid Id, string Title, RoomType? RoomType, List<GalleryPhotoResponse> Photos, GalleryVotesResponse? Votes, RoomSizeResponse? Size)
{
    /// <summary>The response for a room.</summary>
    /// <param name="room">The room.</param>
    public static GalleryRoomResponse From(GalleryRoom room)
    {
        var photos = room.Takes.Count == 0
            ? [new GalleryPhotoResponse(Constants.Routes.GalleryRoomPhotoUrl(room.Room.Id, room.Room.PhotoSetId), room.Room.Width, room.Room.Height, "")]
            : room.Takes.Select(GalleryPhotoResponse.From).ToList();
        var size = room.Plan is { } plan ? new RoomSizeResponse(plan.Width, plan.Length, plan.Height) : null;

        return new(room.Room.Id, room.Title, room.RoomType, photos, room.Votes is { } votes ? GalleryVotesResponse.From(votes) : null, size);
    }
}
