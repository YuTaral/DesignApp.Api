using DesignApp.Application.Interfaces;
using DesignApp.Domain.Entities;


namespace DesignApp.Application.UseCases;

/// <summary>Reads the user's floors.</summary>
/// <param name="floors">Loads the floors.</param>
/// <param name="currentUser">Whose floors are read.</param>
public sealed class GetFloors(IFloorRepository floors, ICurrentUser currentUser)
{
    /// <summary>All of the user's floors, oldest first.</summary>
    /// <param name="cancellationToken">Cancels the query.</param>
    public async Task<IReadOnlyList<Floor>> HandleAsync(CancellationToken cancellationToken)
    {
        return await floors.ListByOwnerAsync(currentUser.Id, cancellationToken);
    }
}
