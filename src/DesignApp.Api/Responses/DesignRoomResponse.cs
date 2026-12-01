using DesignApp.Domain.Entities;

namespace DesignApp.Api.Responses;

/// <summary>One room of a design.</summary>
/// <param name="RoomId">The room.</param>
/// <param name="PhotoUrl">Its current photo, for a thumbnail.</param>
internal sealed record DesignRoomResponse(Guid RoomId, string PhotoUrl)
{
    /// <summary>The response for a room of a design.</summary>
    /// <param name="room">The room.</param>
    /// <param name="stored">Its room, for the photo set its photo is in; <c>null</c> for the uploaded photo.</param>
    public static DesignRoomResponse From(DesignRoom room, Room? stored)
    {
        return new(room.RoomId, Constants.Routes.RoomPhotoUrl(room.RoomId, stored?.PhotoSetId));
    }
}
