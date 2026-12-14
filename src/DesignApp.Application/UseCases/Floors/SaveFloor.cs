using DesignApp.Application.Helpers;
using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Domain.Entities;


namespace DesignApp.Application.UseCases;

/// <summary>Saves a floor as the user left it: its name and where each room is.</summary>
/// <param name="floors">Loads and saves the floors.</param>
/// <param name="plans">Checks the rooms are the user's.</param>
/// <param name="floorRooms">Checks newly added rooms are the floor's design's.</param>
/// <param name="currentUser">Whose floor may be changed.</param>
/// <param name="clock">Stamps the change.</param>
public sealed class SaveFloor(IFloorRepository floors, IPlanRepository plans, FloorRooms floorRooms, ICurrentUser currentUser, TimeProvider clock)
{
    /// <summary>Saves the floor.</summary>
    /// <param name="id">The floor.</param>
    /// <param name="name">Its name.</param>
    /// <param name="rooms">The rooms on it and their places.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>
    /// The floor; why it can't be saved (a room isn't the user's or is on another floor, or a value is invalid); or
    /// <c>null</c> when the user has no such floor.
    /// </returns>
    public async Task<Result<Floor>?> HandleAsync(Guid id, string name, IReadOnlyList<FloorPlace> rooms, CancellationToken cancellationToken)
    {
        var all = await floors.ListByOwnerAsync(currentUser.Id, cancellationToken);
        var floor = all.SingleOrDefault(f => f.Id == id);

        if (floor is null)
        {
            return null;
        }

        var built = await plans.ListByOwnerAsync(currentUser.Id, cancellationToken);
        var owned = built.Select(p => p.Id).ToHashSet();
        var elsewhere = all.Where(f => f.Id != id).SelectMany(f => f.Rooms).Select(r => r.PlanId).ToHashSet();

        var problem = Floor.NameProblem(name)
            ?? Floor.RoomsProblem([.. rooms.Select(r => r.PlanId)])
            ?? rooms.Select(r => FloorRoom.PlaceProblem(r.X, r.Y, r.Turn)).FirstOrDefault(p => p is not null);

        if (rooms.Any(r => !owned.Contains(r.PlanId)))
        {
            problem ??= Domain.Constants.Messages.NotYourFloorRoom;
        }

        if (rooms.Any(r => elsewhere.Contains(r.PlanId)))
        {
            problem ??= Domain.Constants.Messages.RoomOnAnotherFloor;
        }

        if (problem is not null)
        {
            return Result.Failure<Floor>(problem);
        }

        foreach (var added in built.Where(p => rooms.Any(r => r.PlanId == p.Id) && floor.Rooms.All(r => r.PlanId != p.Id)))
        {
            if (!await floorRooms.ClaimAsync(added, floor.DesignId, cancellationToken))
            {
                return Result.Failure<Floor>(Domain.Constants.Messages.RoomInAnotherDesign);
            }
        }

        floor.Rename(name, clock.GetUtcNow());
        floor.Arrange([.. rooms.Select(r => new FloorRoom(r.PlanId, r.X, r.Y, r.Turn))], clock.GetUtcNow());
        await floors.SaveChangesAsync(cancellationToken);

        return floor;
    }
}
