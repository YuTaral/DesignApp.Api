using DesignApp.Application.Helpers;
using DesignApp.Application.Interfaces;
using DesignApp.Domain.Entities;
using DesignApp.Domain.Exceptions;


namespace DesignApp.Application.UseCases;

/// <summary>
/// Takes a room out of a design and deletes its photos: rooms are only kept inside a design. A built room goes with every
/// set of its photos in the design, and comes off the design's floors.
/// </summary>
/// <param name="rooms">Finds the room.</param>
/// <param name="designs">Loads the design.</param>
/// <param name="remover">Deletes the room with its files.</param>
/// <param name="plans">Loads the room's plan.</param>
/// <param name="floors">Takes that plan off the design's floors.</param>
/// <param name="currentUser">Whose designs may be changed.</param>
/// <param name="clock">Stamps the change.</param>
public sealed class RemoveRoomFromDesign(
    IRoomRepository rooms, IDesignRepository designs, RoomRemover remover, IPlanRepository plans, IFloorRepository floors,
    ICurrentUser currentUser, TimeProvider clock)
{
    /// <summary>Removes and deletes the room.</summary>
    /// <param name="designId">The design.</param>
    /// <param name="roomId">The room.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The design, or <c>null</c> when the user has no such design, or the room isn't in it.</returns>
    /// <exception cref="DomainException">It is the design's last room.</exception>
    public async Task<Design?> HandleAsync(Guid designId, Guid roomId, CancellationToken cancellationToken)
    {
        var design = await designs.FindAsync(designId, currentUser.Id, cancellationToken);

        if (design is null || design.Rooms.All(r => r.RoomId != roomId))
        {
            return null;
        }

        var room = await rooms.FindAsync(roomId, currentUser.Id, cancellationToken);
        var now = clock.GetUtcNow();

        if (room?.PlanId is not Guid planId)
        {
            design.RemoveRoom(roomId, now);

            // Saving the room's deletion saves the design's change too (one database session).
            if (room is not null)
            {
                await remover.DeleteAsync([room], cancellationToken);
            }
            else
            {
                await designs.SaveChangesAsync(cancellationToken);
            }

            return design;
        }

        var photos = await rooms.ListByPlanAsync(planId, currentUser.Id, cancellationToken);
        Room[] doomed = [.. photos.Where(p => design.Rooms.Any(r => r.RoomId == p.Id))];

        foreach (var photo in doomed)
        {
            design.RemoveRoom(photo.Id, now);
        }

        await LeaveAsync(design, planId, now, cancellationToken);
        await remover.DeleteAsync(doomed, cancellationToken);

        return design;
    }

    /// <summary>Takes the plan out of the design and off its floors.</summary>
    /// <param name="design">The design.</param>
    /// <param name="planId">The plan.</param>
    /// <param name="now">The change time.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    private async Task LeaveAsync(Design design, Guid planId, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var plan = await plans.FindAsync(planId, currentUser.Id, cancellationToken);
        var owned = await floors.ListByOwnerAsync(currentUser.Id, cancellationToken);

        foreach (var floor in owned.Where(f => f.DesignId == design.Id && f.Rooms.Any(r => r.PlanId == planId)))
        {
            floor.Arrange([.. floor.Rooms.Where(r => r.PlanId != planId)], now);
        }

        if (plan?.DesignId == design.Id)
        {
            plan.LeaveDesign();
        }
    }
}
