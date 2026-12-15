using DesignApp.Domain.Exceptions;
using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.Domain.Entities;

/// <summary>
/// A room photo: one the user uploaded or opened from the built-in library (which the room's AI reads into a plan to
/// build in 3D), or the photos Generate made of a plan (several to choose from, one of them the room's photo).
/// </summary>
public sealed class Room
{
    /// <summary>The room's id (a time-ordered UUID v7).</summary>
    public Guid Id { get; private set; }
    /// <summary>The user who uploaded the room.</summary>
    public string OwnerId { get; private set; } = "";
    /// <summary>Storage key of the processed photo.</summary>
    public string PhotoKey { get; private set; } = "";
    /// <summary>Width of the stored photo, in pixels.</summary>
    public int Width { get; private set; }
    /// <summary>Height of the stored photo, in pixels.</summary>
    public int Height { get; private set; }
    /// <summary>When the photo was uploaded.</summary>
    public DateTimeOffset CreatedAt { get; private set; }
    /// <summary>Which AI reads the photo into a plan, and changes its photos.</summary>
    public AiMode AiMode { get; private set; }
    /// <summary>
    /// The built-in library layout this room was copied from (such as <c>minimalist/kitchen/2</c>), or <c>null</c> for
    /// an uploaded photo.
    /// </summary>
    public string? LibraryRoom { get; private set; }
    /// <summary>The room plan whose photos this room holds, or <c>null</c> for an uploaded or library photo.</summary>
    public Guid? PlanId { get; private set; }
    /// <summary>
    /// Which of the room's photos to choose from (<see cref="PhotoTake"/>) is its photo; <c>null</c> for a room with only
    /// its own photo.
    /// </summary>
    public Guid? ChosenTakeId { get; private set; }
    /// <summary>
    /// A new id each time a photo is chosen (<see cref="ChooseTake"/>), named in the address of the room's photo: choosing
    /// again (even a photo chosen before) gives the room a new file under the same path, which browsers keep for good.
    /// <c>null</c> for a room with only its own photo.
    /// </summary>
    public Guid? PhotoSetId { get; private set; }
    /// <summary>The room's 360-degree photo, whose views can be saved as its photos; <c>null</c> for none.</summary>
    public Panorama? Panorama { get; private set; }
    /// <summary>Whether the room's photos are shown to everyone in the gallery.</summary>
    public bool IsPublic { get; private set; }
    /// <summary>When the room was last made public; <c>null</c> while it has never been.</summary>
    public DateTimeOffset? PublishedAt { get; private set; }

    private Room() { } // for EF Core

    /// <summary>Creates a room for a newly uploaded photo.</summary>
    /// <param name="id">Chosen by the caller so the photo can be stored under the room's id before the room is saved.</param>
    /// <param name="ownerId">The uploading user.</param>
    /// <param name="photoKey">Storage key of the processed photo.</param>
    /// <param name="width">Photo width in pixels.</param>
    /// <param name="height">Photo height in pixels.</param>
    /// <param name="now">The upload time.</param>
    /// <param name="aiMode">Which AI reads the photo.</param>
    /// <exception cref="DomainException">The id is empty or the size isn't positive.</exception>
    public static Room Upload(Guid id, string ownerId, string photoKey, int width, int height, DateTimeOffset now, AiMode aiMode = AiMode.Fake)
    {
        if (id == Guid.Empty)
        {
            throw new DomainException(Constants.Messages.RoomNeedsId);
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(ownerId);
        ArgumentException.ThrowIfNullOrWhiteSpace(photoKey);

        if (width <= 0 || height <= 0)
        {
            throw new DomainException(Constants.Messages.PhotoSize);
        }

        return new Room
        {
            Id = id,
            OwnerId = ownerId,
            PhotoKey = photoKey,
            Width = width,
            Height = height,
            CreatedAt = now,
            AiMode = Enum.IsDefined(aiMode) ? aiMode : throw new DomainException(Constants.Messages.UnknownAiMode(aiMode)),
        };
    }

    /// <summary>Creates a room from a built-in library layout's photo, tagged with the layout it came from.</summary>
    /// <param name="id">The new room's id.</param>
    /// <param name="ownerId">The user who opened the library room.</param>
    /// <param name="photoKey">Storage key of the copied photo.</param>
    /// <param name="width">Photo width in pixels.</param>
    /// <param name="height">Photo height in pixels.</param>
    /// <param name="now">The copy time.</param>
    /// <param name="libraryRoom">Which library layout it is, such as <c>minimalist/kitchen/2</c>.</param>
    /// <param name="aiMode">The AI that reads the photo, chosen like an upload's.</param>
    /// <exception cref="DomainException">The id or size is invalid.</exception>
    public static Room FromLibrary(Guid id, string ownerId, string photoKey, int width, int height, DateTimeOffset now, string libraryRoom, AiMode aiMode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(libraryRoom);
        var room = Upload(id, ownerId, photoKey, width, height, now, aiMode);

        room.LibraryRoom = libraryRoom;

        return room;
    }

    /// <summary>Creates a room for the photos Generate makes of a room plan, its photo the first of them.</summary>
    /// <param name="id">The new room's id.</param>
    /// <param name="ownerId">The plan's owner.</param>
    /// <param name="photoKey">Storage key of the room's photo, a copy of the first photo's.</param>
    /// <param name="first">The first photo, already made for this room id.</param>
    /// <param name="now">When it was made.</param>
    /// <param name="aiMode">The plan's AI, which later steps use too.</param>
    /// <param name="planId">The plan.</param>
    /// <exception cref="DomainException">The id or the photo is invalid.</exception>
    public static Room FromPlan(Guid id, string ownerId, string photoKey, PhotoTake first, DateTimeOffset now, AiMode aiMode, Guid planId)
    {
        ArgumentNullException.ThrowIfNull(first);

        if (first.RoomId != id)
        {
            throw new DomainException(Constants.Messages.TakeOfOtherRoom);
        }

        var room = Upload(id, ownerId, photoKey, first.Width, first.Height, now, aiMode);

        room.PlanId = planId;
        room.ChosenTakeId = first.Id;
        room.PhotoSetId = Guid.NewGuid();

        return room;
    }

    /// <summary>
    /// Lets go of the plan whose photos the room holds, as the plan is deleted: the room and its photos (and a 360-degree
    /// photo) stay, without the plan's 3D view.
    /// </summary>
    public void LeavePlan()
    {
        PlanId = null;
    }

    /// <summary>Gives a room of a plan's photos its 360-degree photo.</summary>
    /// <param name="panorama">The panorama, stored in the room's folder.</param>
    /// <exception cref="DomainException">The room holds no plan's photos.</exception>
    public void UsePanorama(Panorama panorama)
    {
        ArgumentNullException.ThrowIfNull(panorama);

        if (PlanId is null)
        {
            throw new DomainException(Constants.Messages.PanoramaNeedsPlan);
        }

        Panorama = panorama;
    }

    /// <summary>
    /// Makes one of the room's photos its photo. The caller copies that photo's file to the room's photo first; the room's
    /// photo gets a new address (<see cref="PhotoSetId"/>).
    /// </summary>
    /// <param name="take">One of the room's photos.</param>
    /// <exception cref="DomainException">The photo is another room's.</exception>
    public void ChooseTake(PhotoTake take)
    {
        ArgumentNullException.ThrowIfNull(take);

        if (take.RoomId != Id)
        {
            throw new DomainException(Constants.Messages.TakeOfOtherRoom);
        }

        (ChosenTakeId, Width, Height, PhotoSetId) = (take.Id, take.Width, take.Height, Guid.NewGuid());
    }

    /// <summary>Shows the room's photos to everyone in the gallery, or takes them out again.</summary>
    /// <param name="isPublic">Whether the room is public.</param>
    /// <param name="now">The time it was made public.</param>
    public void SetPublic(bool isPublic, DateTimeOffset now)
    {
        if (isPublic && !IsPublic)
        {
            PublishedAt = now;
        }

        IsPublic = isPublic;
    }

    /// <summary>
    /// Gives the room to another user: a guest who signs in keeps the rooms made before, under the account.
    /// </summary>
    /// <param name="newOwnerId">The account's user id.</param>
    public void TransferTo(string newOwnerId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newOwnerId);
        OwnerId = newOwnerId;
    }
}
