using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Domain.Entities;


namespace DesignApp.Application.UseCases;

/// <summary>Creates an empty floor of a design.</summary>
/// <param name="floors">Loads and saves the floors.</param>
/// <param name="designs">Checks the design is the user's.</param>
/// <param name="currentUser">Who creates it.</param>
/// <param name="clock">Stamps the floor.</param>
public sealed class CreateFloor(IFloorRepository floors, IDesignRepository designs, ICurrentUser currentUser, TimeProvider clock)
{
    /// <summary>Creates the floor.</summary>
    /// <param name="designId">The design.</param>
    /// <param name="name">Its name.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The floor, or why it can't be made: the design isn't the user's, the name is invalid, or the design is full.</returns>
    public async Task<Result<Floor>> HandleAsync(Guid designId, string name, CancellationToken cancellationToken)
    {
        var design = await designs.FindAsync(designId, currentUser.Id, cancellationToken);
        var owned = await floors.ListByOwnerAsync(currentUser.Id, cancellationToken);
        Floor floor;

        if (design is null)
        {
            return Result.Failure<Floor>(Domain.Constants.Messages.FloorDesignMissing);
        }

        if (owned.Count(f => f.DesignId == designId) >= Domain.Constants.Floors.MaxPerDesign)
        {
            return Result.Failure<Floor>(Domain.Constants.Messages.TooManyFloors);
        }

        if (Floor.NameProblem(name) is string problem)
        {
            return Result.Failure<Floor>(problem);
        }

        floor = Floor.Create(currentUser.Id, designId, name, clock.GetUtcNow());
        floors.Add(floor);
        await floors.SaveChangesAsync(cancellationToken);

        return floor;
    }
}
