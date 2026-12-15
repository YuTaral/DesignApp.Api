using DesignApp.Domain.Exceptions;
using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.Domain.Entities;

/// <summary>
/// A home or project: a name, a short description, its floors and its rooms, each with its own edits
/// on top of its original photo. A room belongs to at most one design. A design may start with no room,
/// but its last one can't be removed.
/// </summary>
public sealed class Design
{
    private readonly List<DesignRoom> _rooms = [];

    /// <summary>The design's id.</summary>
    public Guid Id { get; private set; }
    /// <summary>The user who owns the design.</summary>
    public string OwnerId { get; private set; } = "";
    /// <summary>The name the user gave the design.</summary>
    public string Name { get; private set; } = "";
    /// <summary>A short description; empty when the user gave none.</summary>
    public string Description { get; private set; } = "";
    /// <summary>When the design was created.</summary>
    public DateTimeOffset CreatedAt { get; private set; }
    /// <summary>When the design or one of its rooms was last changed.</summary>
    public DateTimeOffset UpdatedAt { get; private set; }
    /// <summary>Whether the design is shown to everyone in the gallery.</summary>
    public bool IsPublic { get; private set; }
    /// <summary>When the design was last made public; <c>null</c> while it has never been.</summary>
    public DateTimeOffset? PublishedAt { get; private set; }
    /// <summary>The rooms, in the order they were added.</summary>
    public IReadOnlyList<DesignRoom> Rooms => _rooms;

    private Design() { } // for EF Core

    /// <summary>Creates a design with its first room.</summary>
    /// <param name="room">The first room; it must be the owner's.</param>
    /// <param name="ownerId">The user creating the design.</param>
    /// <param name="name">The design's name; it is trimmed.</param>
    /// <param name="description">An optional short description; it is trimmed.</param>
    /// <param name="now">The creation time.</param>
    /// <exception cref="DomainException">The room isn't the owner's, or the name or description is invalid.</exception>
    public static Design Create(Room room, string ownerId, string name, string? description, DateTimeOffset now)
    {
        var design = new Design { Id = Guid.CreateVersion7(now), OwnerId = ownerId, CreatedAt = now };

        design.Rename(name, description, now);
        design.AddRoom(room, now);

        return design;
    }

    /// <summary>Creates a design with no room yet, to add floors and rooms to.</summary>
    /// <param name="ownerId">The user creating the design.</param>
    /// <param name="name">The design's name; it is trimmed.</param>
    /// <param name="description">An optional short description; it is trimmed.</param>
    /// <param name="now">The creation time.</param>
    /// <exception cref="DomainException">The name or description is invalid.</exception>
    public static Design CreateEmpty(string ownerId, string name, string? description, DateTimeOffset now)
    {
        var design = new Design { Id = Guid.CreateVersion7(now), OwnerId = ownerId, CreatedAt = now };

        design.Rename(name, description, now);

        return design;
    }

    /// <summary>Changes the name and description.</summary>
    /// <param name="name">The new name; it is trimmed.</param>
    /// <param name="description">The new description, or null for none; it is trimmed.</param>
    /// <param name="now">The change time.</param>
    /// <exception cref="DomainException">The name or description is too long, or the name is empty.</exception>
    public void Rename(string name, string? description, DateTimeOffset now)
    {
        var details = new DesignDetails(name, description);

        (Name, Description, UpdatedAt) = (details.Name, details.Description, now);
    }

    /// <summary>Shows the design to everyone in the gallery, or takes it out again. Its own time stays as it was.</summary>
    /// <param name="isPublic">Whether the design is public.</param>
    /// <param name="now">The time it was made public.</param>
    public void SetPublic(bool isPublic, DateTimeOffset now)
    {
        if (isPublic && !IsPublic)
        {
            PublishedAt = now;
        }

        IsPublic = isPublic;
    }

    /// <summary>Adds a room, with no edits yet. It may still be analyzed.</summary>
    /// <param name="room">The room; it must be the owner's and not in this design already.</param>
    /// <param name="now">The change time.</param>
    /// <exception cref="DomainException">The room isn't the owner's, is already here, or the design is full.</exception>
    public void AddRoom(Room room, DateTimeOffset now)
    {
        if (room.OwnerId != OwnerId)
        {
            throw new DomainException(Constants.Messages.NotYourRoom);
        }

        if (_rooms.Any(r => r.RoomId == room.Id))
        {
            throw new DomainException(Constants.Messages.RoomAlreadyInThisDesign);
        }

        if (_rooms.Count >= Constants.Designs.MaxRooms)
        {
            throw new DomainException(Constants.Messages.DesignFull);
        }

        _rooms.Add(new DesignRoom(room.Id, _rooms.Count == 0 ? 0 : _rooms.Max(r => r.Position) + 1));
        UpdatedAt = now;
    }

    /// <summary>
    /// Puts a new room in an old one's place (its photos were made again): in the same position, with no edits yet, as
    /// the new room has its own photo.
    /// </summary>
    /// <param name="oldRoomId">The room replaced.</param>
    /// <param name="room">The new room; it must be the owner's and not in this design already.</param>
    /// <param name="now">The change time.</param>
    /// <exception cref="DomainException">The old room isn't here, or the new one isn't the owner's or is already here.</exception>
    public void ReplaceRoom(Guid oldRoomId, Room room, DateTimeOffset now)
    {
        var index = _rooms.FindIndex(r => r.RoomId == oldRoomId);

        if (index < 0)
        {
            throw new DomainException(Constants.Messages.RoomNotInDesign);
        }

        if (room.OwnerId != OwnerId)
        {
            throw new DomainException(Constants.Messages.NotYourRoom);
        }

        if (_rooms.Any(r => r.RoomId == room.Id))
        {
            throw new DomainException(Constants.Messages.RoomAlreadyInThisDesign);
        }

        _rooms[index] = new DesignRoom(room.Id, _rooms[index].Position);
        UpdatedAt = now;
    }

    /// <summary>Takes a room out of the design. The last room can't be removed: delete the design instead.</summary>
    /// <param name="roomId">The room.</param>
    /// <param name="now">The change time.</param>
    /// <exception cref="DomainException">The room isn't here, or it is the last one.</exception>
    public void RemoveRoom(Guid roomId, DateTimeOffset now)
    {
        var entry = _rooms.SingleOrDefault(r => r.RoomId == roomId)
            ?? throw new DomainException(Constants.Messages.RoomNotInDesign);

        if (_rooms.Count == 1)
        {
            throw new DomainException(Constants.Messages.LastRoom);
        }

        _rooms.Remove(entry);
        UpdatedAt = now;
    }
}
