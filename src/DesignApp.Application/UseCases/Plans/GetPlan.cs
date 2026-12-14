using DesignApp.Application.Helpers;
using DesignApp.Application.Interfaces;
using DesignApp.Domain.Objects;
using DesignApp.Domain.Entities;

namespace DesignApp.Application.UseCases;

/// <summary>Reads one of the current user's built rooms.</summary>
/// <param name="plans">Where plans are stored.</param>
/// <param name="currentUser">The signed-in user or guest.</param>
/// <param name="catalog">Measured products used only for temporary automatic guides.</param>
public sealed class GetPlan(IPlanRepository plans, ICurrentUser currentUser, IObjectCatalog catalog)
{
    /// <summary>Finds the plan.</summary>
    /// <param name="id">The plan's id.</param>
    /// <param name="guide">Optional automatic layout palette. The returned layout is never persisted.</param>
    /// <param name="cancellationToken">Cancels the read.</param>
    /// <returns>The plan, or <c>null</c> when the user has no such plan.</returns>
    public async Task<RoomPlan?> HandleAsync(Guid id, PhotoPalette? guide, CancellationToken cancellationToken)
    {
        var plan = await plans.FindAsync(id, currentUser.Id, cancellationToken);

        if (plan is null || guide is null)
        {
            return plan;
        }

        var items = StarterLayout.PhotoItems(plan, guide, catalog);

        return items.Count == 0 ? plan : plan.WithPhotoLayout(items);
    }
}
