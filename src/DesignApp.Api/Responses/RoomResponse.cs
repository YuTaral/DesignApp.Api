using DesignApp.Domain.Entities;

using static DesignApp.Domain.Constants;

namespace DesignApp.Api.Responses;

/// <summary>A room as the API returns it to the frontend.</summary>
/// <param name="Id">The room's id.</param>
/// <param name="Width">Width of the stored photo, in pixels.</param>
/// <param name="Height">Height of the stored photo, in pixels.</param>
/// <param name="PhotoUrl">Where to load its photo, relative to the API's base URL.</param>
/// <param name="CreatedAt">When the photo was uploaded.</param>
/// <param name="AiMode">Which AI the room's later steps use (reading it into a plan, changing its photos).</param>
/// <param name="LibraryRoom">The built-in library layout its photo came from, such as <c>minimalist/kitchen/2</c>; <c>null</c> for an upload.</param>
/// <param name="PlanId">The room plan whose photos it holds; <c>null</c> for an upload or a library room.</param>
/// <param name="ChosenTakeId">Which of its photos to choose from is its photo; <c>null</c> when it has none.</param>
/// <param name="PhotoSetId">Named in its photo address, new each time a photo is chosen; <c>null</c> when it has none.</param>
/// <param name="Panorama">Its 360-degree photo, whose views can be saved as its photos; <c>null</c> when it has none.</param>
/// <param name="IsPublic">Whether everyone can see its photos in the gallery.</param>
public sealed record RoomResponse(
    Guid Id,
    int Width,
    int Height,
    string PhotoUrl,
    DateTimeOffset CreatedAt,
    AiMode AiMode,
    string? LibraryRoom,
    Guid? PlanId,
    Guid? ChosenTakeId,
    Guid? PhotoSetId,
    PanoramaResponse? Panorama,
    bool IsPublic)
{
    /// <summary>Maps a domain room to its API shape.</summary>
    /// <param name="room">The room to map.</param>
    public static RoomResponse From(Room room)
    {
        return new(
            room.Id,
            room.Width,
            room.Height,
            Constants.Routes.RoomPhotoUrl(room.Id, room.PhotoSetId),
            room.CreatedAt,
            room.AiMode,
            room.LibraryRoom,
            room.PlanId,
            room.ChosenTakeId,
            room.PhotoSetId,
            room.Panorama is { } panorama ? new PanoramaResponse(Constants.Routes.RoomPanoramaUrl(room.Id), panorama.Width, panorama.Height, panorama.StartYaw) : null,
            room.IsPublic);
    }
}
