using DesignApp.Application.Interfaces;


namespace DesignApp.Application.UseCases;

/// <summary>Deletes a floor; its rooms stay.</summary>
/// <param name="floors">Loads and deletes the floor.</param>
/// <param name="currentUser">Whose floor may be deleted.</param>
public sealed class DeleteFloor(IFloorRepository floors, ICurrentUser currentUser)
{
    /// <summary>Deletes the floor.</summary>
    /// <param name="id">The floor.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>False when the user has no such floor.</returns>
    public async Task<bool> HandleAsync(Guid id, CancellationToken cancellationToken)
    {
        var all = await floors.ListByOwnerAsync(currentUser.Id, cancellationToken);
        var floor = all.SingleOrDefault(f => f.Id == id);

        if (floor is null)
        {
            return false;
        }

        floors.Remove(floor);
        await floors.SaveChangesAsync(cancellationToken);

        return true;
    }
}
