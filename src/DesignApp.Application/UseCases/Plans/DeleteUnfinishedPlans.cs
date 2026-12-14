using DesignApp.Application.Interfaces;

namespace DesignApp.Application.UseCases;

/// <summary>
/// Deletes the built rooms nobody photographed: a room is only kept once it has a photo. The builder deletes one when it
/// is left; this catches those left by closing the browser, after <see cref="Constants.Rooms.UnsavedLifetime"/> without
/// a change. Deleting a room takes it off its floor.
/// </summary>
/// <param name="plans">Deletes the rooms.</param>
/// <param name="clock">Says what "older than" means now.</param>
public sealed class DeleteUnfinishedPlans(IPlanRepository plans, TimeProvider clock)
{
    /// <summary>Deletes the expired rooms without a photo.</summary>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>How many rooms were deleted.</returns>
    public Task<int> HandleAsync(CancellationToken cancellationToken)
    {
        return plans.DeleteUnfinishedBeforeAsync(clock.GetUtcNow() - Constants.Rooms.UnsavedLifetime, cancellationToken);
    }
}
