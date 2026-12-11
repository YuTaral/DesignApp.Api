using DesignApp.Application.Helpers;
using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Domain.Entities;
using DesignApp.Domain.Exceptions;
using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.Application.UseCases;

/// <summary>
/// Starts a room the user builds from scratch: its type and walls, and, unless the user wants an empty room, a starting
/// layout of furniture, windows and a door sized for it (<see cref="StarterLayout"/>). Started from a design (Add room on
/// its page), the room's photos go into that design.
/// </summary>
/// <param name="plans">Where plans are stored.</param>
/// <param name="currentUser">The signed-in user or guest.</param>
/// <param name="clock">The current time.</param>
/// <param name="catalog">The objects each room type starts with.</param>
/// <param name="planDesigns">Checks the design the room is started from.</param>
public sealed class CreatePlan(IPlanRepository plans, ICurrentUser currentUser, TimeProvider clock, IObjectCatalog catalog, PlanDesigns planDesigns)
{
    /// <summary>Creates the plan.</summary>
    /// <param name="request">The room to start: its name, type, walls, look, AI and design.</param>
    /// <param name="cancellationToken">Cancels the save.</param>
    /// <returns>The new plan, or why the design can't take it (not the user's, or full).</returns>
    /// <exception cref="DomainException">The name, type or walls are invalid.</exception>
    public async Task<Result<RoomPlan>> HandleAsync(NewPlan request, CancellationToken cancellationToken)
    {
        var design = await planDesigns.ForNewPlanAsync(request.DesignId, currentUser.Id, cancellationToken);

        if (!design.Succeeded)
        {
            return Result.Failure<RoomPlan>(design.Error);
        }

        var now = clock.GetUtcNow();
        var plan = RoomPlan.Create(Guid.CreateVersion7(now), currentUser.Id, request.Name, request.RoomType, request.Width, request.Length, request.Height,
            request.WallColor, request.FloorColor, request.FloorType, request.AiMode, now);
        var items = request.Furnish
            ? StarterLayout.For(request.RoomType, request.Width, request.Length, request.Height, catalog.ForRoom(request.RoomType))
            : [];
        var chosenLook = request.Finish ?? (request.Furnish ? StarterLayout.FinishFor(request.RoomType) : RoomFinish.Default);
        var look = request.FloorTiles is not { } tiles ? chosenLook : chosenLook.WithFloorTiles(tiles);

        plan.Update(plan.Name, plan.Outline, request.Height, request.WallColor, request.FloorColor, request.FloorType, plan.Viewpoint, items, now, look);
        plan.ChooseDesign(design.Value, request.NewDesign);
        plans.Add(plan);
        await plans.SaveChangesAsync(cancellationToken);

        return plan;
    }
}
