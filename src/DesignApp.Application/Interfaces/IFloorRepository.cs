using DesignApp.Domain.Entities;


namespace DesignApp.Application.Interfaces;

/// <summary>Loads and saves floors in the database.</summary>
public interface IFloorRepository
{
    /// <summary>Tracks a new floor; it is written on the next <see cref="SaveChangesAsync"/>.</summary>
    /// <param name="floor">The floor to add.</param>
    void Add(Floor floor);

    /// <summary>Marks a floor for deletion on the next <see cref="SaveChangesAsync"/>.</summary>
    /// <param name="floor">The floor to delete.</param>
    void Remove(Floor floor);

    /// <summary>Every floor of an owner, with its rooms, oldest first.</summary>
    /// <param name="ownerId">The account or guest.</param>
    /// <param name="cancellationToken">Cancels the query.</param>
    Task<IReadOnlyList<Floor>> ListByOwnerAsync(string ownerId, CancellationToken cancellationToken);

    /// <summary>Writes all added, changed and removed floors to the database.</summary>
    /// <param name="cancellationToken">Cancels the save.</param>
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
