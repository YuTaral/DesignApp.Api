using DesignApp.Domain.Exceptions;

using static DesignApp.Domain.Constants;

namespace DesignApp.Domain.Entities;

/// <summary>
/// Built rooms arranged side by side on one plan. A room is on at most one floor; taking it off, or deleting the
/// floor, keeps the room.
/// </summary>
public sealed class Floor
{
    private readonly List<FloorRoom> _rooms = [];

    /// <summary>The floor's id.</summary>
    public Guid Id { get; private set; }
    /// <summary>The account or guest it belongs to.</summary>
    public string OwnerId { get; private set; } = "";
    /// <summary>The name the user gave the floor.</summary>
    public string Name { get; private set; } = "";
    /// <summary>When the floor was created.</summary>
    public DateTimeOffset CreatedAt { get; private set; }
    /// <summary>When its name or rooms last changed.</summary>
    public DateTimeOffset UpdatedAt { get; private set; }
    /// <summary>The rooms on it, with where each one is.</summary>
    public IReadOnlyList<FloorRoom> Rooms => _rooms;

    private Floor() { } // for EF Core

    /// <summary>Creates an empty floor.</summary>
    /// <param name="ownerId">The account or guest creating it.</param>
    /// <param name="name">Its name; it is trimmed.</param>
    /// <param name="now">The creation time.</param>
    /// <exception cref="DomainException">The name is empty or too long.</exception>
    public static Floor Create(string ownerId, string name, DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ownerId);

        var floor = new Floor { Id = Guid.CreateVersion7(now), OwnerId = ownerId, CreatedAt = now };

        floor.Rename(name, now);

        return floor;
    }

    /// <summary>Why a floor can't have this name, or <c>null</c> when it can.</summary>
    /// <param name="name">The name; spaces around it don't count.</param>
    public static string? NameProblem(string? name)
    {
        var length = (name ?? "").Trim().Length;

        return length is 0 or > Floors.MaxNameLength ? Constants.Messages.FloorName : null;
    }

    /// <summary>Why these rooms can't all be on one floor, or <c>null</c> when they can.</summary>
    /// <param name="planIds">The rooms' plans.</param>
    public static string? RoomsProblem(IReadOnlyCollection<Guid> planIds)
    {
        ArgumentNullException.ThrowIfNull(planIds);

        if (planIds.Count > Floors.MaxRooms)
        {
            return Constants.Messages.FloorFull;
        }

        return planIds.Distinct().Count() != planIds.Count ? Constants.Messages.RoomTwiceOnFloor : null;
    }

    /// <summary>Gives the floor a new name.</summary>
    /// <param name="name">The name; it is trimmed.</param>
    /// <param name="now">The change time.</param>
    /// <exception cref="DomainException">The name is empty or too long.</exception>
    public void Rename(string name, DateTimeOffset now)
    {
        if (NameProblem(name) is string problem)
        {
            throw new DomainException(problem);
        }

        (Name, UpdatedAt) = (name.Trim(), now);
    }

    /// <summary>
    /// Puts exactly these rooms on the floor, where they say: rooms already here move, new ones are added and the rest
    /// are taken off.
    /// </summary>
    /// <param name="rooms">Each room's place; whose rooms they are is checked by the caller.</param>
    /// <param name="now">The change time.</param>
    /// <exception cref="DomainException">A room is listed twice, or there are too many.</exception>
    public void Arrange(IReadOnlyList<FloorRoom> rooms, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(rooms);

        if (RoomsProblem([.. rooms.Select(r => r.PlanId)]) is string problem)
        {
            throw new DomainException(problem);
        }

        _rooms.RemoveAll(existing => rooms.All(r => r.PlanId != existing.PlanId));

        foreach (var room in rooms)
        {
            var existing = _rooms.SingleOrDefault(r => r.PlanId == room.PlanId);

            if (existing is null)
            {
                _rooms.Add(new FloorRoom(room.PlanId, room.X, room.Y, room.Turn));
            }
            else
            {
                existing.MoveTo(room.X, room.Y, room.Turn);
            }
        }

        UpdatedAt = now;
    }

    /// <summary>Gives the floor to another owner (a guest who signed up).</summary>
    /// <param name="newOwnerId">The account.</param>
    public void TransferTo(string newOwnerId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newOwnerId);
        OwnerId = newOwnerId;
    }
}
