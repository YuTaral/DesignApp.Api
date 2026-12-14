using DesignApp.Application.Interfaces;
using DesignApp.Domain.Entities;

namespace DesignApp.UnitTests;

/// <summary>In-memory floors.</summary>
internal sealed class FakeFloors : IFloorRepository
{
    /// <summary>The floors, saved or not.</summary>
    public List<Floor> All { get; } = [];

    /// <inheritdoc/>
    public void Add(Floor floor)
    {
        All.Add(floor);
    }

    /// <inheritdoc/>
    public void Remove(Floor floor)
    {
        All.Remove(floor);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<Floor>> ListByOwnerAsync(string ownerId, CancellationToken cancellationToken)
    {
        return Task.FromResult<IReadOnlyList<Floor>>([.. All.Where(f => f.OwnerId == ownerId)]);
    }

    /// <inheritdoc/>
    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
