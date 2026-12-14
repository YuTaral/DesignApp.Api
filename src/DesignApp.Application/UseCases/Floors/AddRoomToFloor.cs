using DesignApp.Application.Helpers;
using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Domain.Entities;


namespace DesignApp.Application.UseCases;

/// <summary>Puts a built room on a floor, a wall's width right of the rooms already there.</summary>
/// <param name="floors">Loads and saves the floors.</param>
/// <param name="plans">Loads the rooms, for their sizes.</param>
/// <param name="floorRooms">Checks the room is the floor's design's.</param>
/// <param name="currentUser">Whose floor and room these are.</param>
/// <param name="clock">Stamps the change.</param>
public sealed class AddRoomToFloor(IFloorRepository floors, IPlanRepository plans, FloorRooms floorRooms, ICurrentUser currentUser, TimeProvider clock)
{
    /// <summary>Adds the room; adding one already on this floor changes nothing.</summary>
    /// <param name="id">The floor.</param>
    /// <param name="planId">The room.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>
    /// The floor; why the room can't go on it (it isn't the user's or its design's, is on another floor, or the floor is
    /// full); or
    /// <c>null</c> when the user has no such floor.
    /// </returns>
    public async Task<Result<Floor>?> HandleAsync(Guid id, Guid planId, CancellationToken cancellationToken)
    {
        var all = await floors.ListByOwnerAsync(currentUser.Id, cancellationToken);
        var floor = all.SingleOrDefault(f => f.Id == id);

        if (floor is null)
        {
            return null;
        }

        var built = await plans.ListByOwnerAsync(currentUser.Id, cancellationToken);
        var owned = built.ToDictionary(p => p.Id);

        if (!owned.TryGetValue(planId, out var plan))
        {
            return Result.Failure<Floor>(Domain.Constants.Messages.NotYourFloorRoom);
        }

        if (floor.Rooms.Any(r => r.PlanId == planId))
        {
            return floor;
        }

        if (all.SelectMany(f => f.Rooms).Any(r => r.PlanId == planId))
        {
            return Result.Failure<Floor>(Domain.Constants.Messages.RoomOnAnotherFloor);
        }

        if (floor.Rooms.Count >= Domain.Constants.Floors.MaxRooms)
        {
            return Result.Failure<Floor>(Domain.Constants.Messages.FloorFull);
        }

        if (!await floorRooms.ClaimAsync(plan, floor.DesignId, cancellationToken))
        {
            return Result.Failure<Floor>(Domain.Constants.Messages.RoomInAnotherDesign);
        }

        floor.Arrange([.. floor.Rooms, NextTo(floor, owned, planId)], clock.GetUtcNow());
        await floors.SaveChangesAsync(cancellationToken);

        return floor;
    }

    /// <summary>The place against the right of the floor's rooms, level with the topmost; the origin when it has none.</summary>
    /// <param name="floor">The floor.</param>
    /// <param name="plans">The user's rooms by id, for their sizes.</param>
    /// <param name="planId">The room to place.</param>
    private static FloorRoom NextTo(Floor floor, Dictionary<Guid, RoomPlan> plans, Guid planId)
    {
        if (floor.Rooms.Count == 0)
        {
            return new FloorRoom(planId, 0, 0, 0);
        }

        var right = floor.Rooms.Max(r => r.X + ((r.Turn % 180 == 0 ? plans[r.PlanId].Width : plans[r.PlanId].Length) * 100));
        var left = Math.Round(right + Domain.Constants.Floors.WallGap);
        var top = floor.Rooms.Min(r => r.Y);

        return new FloorRoom(planId, Math.Min(left, Domain.Constants.Floors.MaxPosition), top, 0);
    }
}
