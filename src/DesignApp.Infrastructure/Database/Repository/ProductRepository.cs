using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DesignApp.Infrastructure.Database;

/// <summary>The shared products in Postgres.</summary>
/// <param name="db">The database.</param>
internal sealed class ProductRepository(AppDbContext db) : IProductRepository
{
    /// <inheritdoc/>
    public void Add(UploadedProduct product)
    {
        db.UploadedProducts.Add(product);
    }

    /// <inheritdoc/>
    public void Remove(UploadedProduct product)
    {
        db.UploadedProducts.Remove(product);
    }

    /// <inheritdoc/>
    public Task<UploadedProduct?> FindAsync(Guid id, string ownerId, CancellationToken cancellationToken)
    {
        return db.UploadedProducts.SingleOrDefaultAsync(p => p.Id == id && p.OwnerId == ownerId, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<UploadedProduct?> FindAnyAsync(Guid id, CancellationToken cancellationToken)
    {
        return db.UploadedProducts.AsNoTracking().SingleOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<UploadedProduct>> ListAsync(ProductQuery query, CancellationToken cancellationToken)
    {
        var found = db.UploadedProducts.AsNoTracking();

        if (query.Category is { } category)
        {
            found = found.Where(p => p.Category == category);
        }

        if (query.Ids is { } ids)
        {
            found = found.Where(p => ids.Contains(p.Id));
        }

        return await found.OrderBy(p => p.Category).ThenBy(p => p.Name).ThenBy(p => p.Id).Skip(query.Skip).Take(query.Take).ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public Task<int> CountByOwnerAsync(string ownerId, CancellationToken cancellationToken)
    {
        return db.UploadedProducts.CountAsync(p => p.OwnerId == ownerId, cancellationToken);
    }

    /// <inheritdoc/>
    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return db.SaveChangesAsync(cancellationToken);
    }
}
