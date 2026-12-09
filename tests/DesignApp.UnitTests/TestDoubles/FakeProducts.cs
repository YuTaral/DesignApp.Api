using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Domain.Entities;

namespace DesignApp.UnitTests;

/// <summary>In-memory product repository that records saves and can be told to fail them.</summary>
internal sealed class FakeProducts : IProductRepository
{
    private readonly List<UploadedProduct> _pending = [];

    /// <summary>When set, saving throws as if the database were down.</summary>
    public bool FailOnSave { get; set; }

    /// <summary>Products written by a successful save.</summary>
    public List<UploadedProduct> Saved { get; } = [];

    /// <inheritdoc/>
    public void Add(UploadedProduct product)
    {
        _pending.Add(product);
    }

    /// <inheritdoc/>
    public void Remove(UploadedProduct product)
    {
        Saved.Remove(product);
    }

    /// <inheritdoc/>
    public Task<UploadedProduct?> FindAsync(Guid id, string ownerId, CancellationToken cancellationToken)
    {
        return Task.FromResult(Saved.FirstOrDefault(p => p.Id == id && p.OwnerId == ownerId));
    }

    /// <inheritdoc/>
    public Task<UploadedProduct?> FindAnyAsync(Guid id, CancellationToken cancellationToken)
    {
        return Task.FromResult(Saved.FirstOrDefault(p => p.Id == id));
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<UploadedProduct>> ListAsync(ProductQuery query, CancellationToken cancellationToken)
    {
        var found = Saved.Where(p => (query.Category is null || p.Category == query.Category) && (query.Ids is null || query.Ids.Contains(p.Id)));

        return Task.FromResult<IReadOnlyList<UploadedProduct>>([.. found.Skip(query.Skip).Take(query.Take)]);
    }

    /// <inheritdoc/>
    public Task<int> CountByOwnerAsync(string ownerId, CancellationToken cancellationToken)
    {
        return Task.FromResult(Saved.Count(p => p.OwnerId == ownerId));
    }

    /// <inheritdoc/>
    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        if (FailOnSave)
        {
            throw new InvalidOperationException("database down");
        }

        Saved.AddRange(_pending);
        _pending.Clear();

        return Task.CompletedTask;
    }
}
