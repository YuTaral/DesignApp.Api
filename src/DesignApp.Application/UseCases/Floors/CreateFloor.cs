using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Domain.Entities;


namespace DesignApp.Application.UseCases;

/// <summary>Creates an empty floor.</summary>
/// <param name="floors">Loads and saves the floors.</param>
/// <param name="currentUser">Who creates it.</param>
/// <param name="clock">Stamps the floor.</param>
public sealed class CreateFloor(IFloorRepository floors, ICurrentUser currentUser, TimeProvider clock)
{
    /// <summary>Creates the floor.</summary>
    /// <param name="name">Its name.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The floor, or why it can't be made: the name is invalid, or the user has as many as allowed.</returns>
    public async Task<Result<Floor>> HandleAsync(string name, CancellationToken cancellationToken)
    {
        var owned = await floors.ListByOwnerAsync(currentUser.Id, cancellationToken);
        Floor floor;

        if (owned.Count >= Domain.Constants.Floors.MaxPerUser)
        {
            return Result.Failure<Floor>(Domain.Constants.Messages.TooManyFloors);
        }

        if (Floor.NameProblem(name) is string problem)
        {
            return Result.Failure<Floor>(problem);
        }

        floor = Floor.Create(currentUser.Id, name, clock.GetUtcNow());
        floors.Add(floor);
        await floors.SaveChangesAsync(cancellationToken);

        return floor;
    }
}
