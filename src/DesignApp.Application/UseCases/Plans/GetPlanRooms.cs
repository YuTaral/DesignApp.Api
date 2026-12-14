using DesignApp.Application.Interfaces;
using DesignApp.Domain.Entities;

namespace DesignApp.Application.UseCases;

/// <summary>Lists the rooms holding the photos of one of the current user's built rooms.</summary>
/// <param name="plans">Where plans are stored.</param>
/// <param name="rooms">Loads the user's rooms.</param>
/// <param name="currentUser">The signed-in user or guest.</param>
public sealed class GetPlanRooms(IPlanRepository plans, IRoomRepository rooms, ICurrentUser currentUser)
{
    /// <summary>Lists them, newest first.</summary>
    /// <param name="planId">The plan's id.</param>
    /// <param name="cancellationToken">Cancels the queries.</param>
    /// <returns>The rooms, or <c>null</c> when the user has no such plan.</returns>
    public async Task<IReadOnlyList<Room>?> HandleAsync(Guid planId, CancellationToken cancellationToken)
    {
        var plan = await plans.FindAsync(planId, currentUser.Id, cancellationToken);

        if (plan is null)
        {
            return null;
        }

        var owned = await rooms.ListByOwnerAsync(currentUser.Id, cancellationToken);

        return [.. owned.Where(r => r.PlanId == planId)];
    }
}
