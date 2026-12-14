using DesignApp.Application.Interfaces;
using DesignApp.Domain.Entities;

namespace DesignApp.Application.Helpers;

/// <summary>
/// Which rooms may go on a design's floors: that design's, and those in no design, which become its own. A room is a
/// design's when its photos go there, or the design holds one of them.
/// </summary>
/// <param name="designs">Loads the user's designs.</param>
/// <param name="rooms">Loads the rooms holding a plan's photos.</param>
public sealed class FloorRooms(IDesignRepository designs, IRoomRepository rooms)
{
    /// <summary>Makes the plan the design's, unless another design has it. Saved with the floor.</summary>
    /// <param name="plan">The room to put on a floor.</param>
    /// <param name="designId">The floor's design.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>False when the room belongs to another design.</returns>
    public async Task<bool> ClaimAsync(RoomPlan plan, Guid designId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plan);

        var owned = await designs.ListByOwnerAsync(plan.OwnerId, cancellationToken);
        var photos = await rooms.ListByPlanAsync(plan.Id, plan.OwnerId, cancellationToken);
        var holder = owned.FirstOrDefault(d => d.Id == plan.DesignId)
            ?? owned.FirstOrDefault(d => d.Rooms.Any(r => photos.Any(p => p.Id == r.RoomId)));

        if (holder is not null && holder.Id != designId)
        {
            return false;
        }

        if (plan.DesignId != designId)
        {
            plan.UseDesign(designId);
        }

        return true;
    }
}
