using DesignApp.Application.Interfaces;
using DesignApp.Domain.Entities;

namespace DesignApp.UnitTests.TestDoubles;

/// <summary>Floors held in memory.</summary>
internal sealed class FakeFloors : IFloorRepository
{
    private readonly List<Floor> _floors = [];

    public void Add(Floor floor)
    {
        _floors.Add(floor);
    }

    public void Remove(Floor floor)
    {
        _floors.Remove(floor);
    }

    public Task<IReadOnlyList<Floor>> ListByOwnerAsync(string ownerId, CancellationToken cancellationToken)
    {
        return Task.FromResult<IReadOnlyList<Floor>>([.. _floors.Where(f => f.OwnerId == ownerId)]);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
