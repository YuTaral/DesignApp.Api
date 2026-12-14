using DesignApp.Application.Interfaces;
using DesignApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DesignApp.Infrastructure.Database;

/// <summary>EF Core implementation of <see cref="IFloorRepository"/>. A floor's rooms load with it (they're owned).</summary>
/// <param name="db">The database session.</param>
internal sealed class FloorRepository(AppDbContext db) : IFloorRepository
{
    /// <inheritdoc/>
    public void Add(Floor floor)
    {
        db.Floors.Add(floor);
    }

    /// <inheritdoc/>
    public void Remove(Floor floor)
    {
        db.Floors.Remove(floor);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Floor>> ListByOwnerAsync(string ownerId, CancellationToken cancellationToken)
    {
        return await db.Floors.Where(f => f.OwnerId == ownerId).OrderBy(f => f.CreatedAt).ThenBy(f => f.Id).ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return db.SaveChangesAsync(cancellationToken);
    }
}
