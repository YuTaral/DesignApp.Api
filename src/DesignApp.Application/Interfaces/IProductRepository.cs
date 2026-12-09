using DesignApp.Application.Objects;
using DesignApp.Domain.Entities;

namespace DesignApp.Application.Interfaces;

/// <summary>Where the products users upload and share are stored.</summary>
public interface IProductRepository
{
    /// <summary>Adds a new product, saved with the next <see cref="SaveChangesAsync"/>.</summary>
    /// <param name="product">The product.</param>
    void Add(UploadedProduct product);

    /// <summary>Deletes a product, with the next <see cref="SaveChangesAsync"/>.</summary>
    /// <param name="product">The product.</param>
    void Remove(UploadedProduct product);

    /// <summary>Finds a product of an owner.</summary>
    /// <param name="id">The product's id.</param>
    /// <param name="ownerId">The account that uploaded it.</param>
    /// <param name="cancellationToken">Cancels the read.</param>
    /// <returns>The product, or <c>null</c> when that owner has no such product.</returns>
    Task<UploadedProduct?> FindAsync(Guid id, string ownerId, CancellationToken cancellationToken);

    /// <summary>Finds any shared product.</summary>
    /// <param name="id">The product's id.</param>
    /// <param name="cancellationToken">Cancels the read.</param>
    /// <returns>The product, or <c>null</c> when there is none.</returns>
    Task<UploadedProduct?> FindAnyAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>The products anyone shared that match, by category and name, one page.</summary>
    /// <param name="query">Which products.</param>
    /// <param name="cancellationToken">Cancels the query.</param>
    Task<IReadOnlyList<UploadedProduct>> ListAsync(ProductQuery query, CancellationToken cancellationToken);

    /// <summary>How many products an owner has shared.</summary>
    /// <param name="ownerId">The account.</param>
    /// <param name="cancellationToken">Cancels the query.</param>
    Task<int> CountByOwnerAsync(string ownerId, CancellationToken cancellationToken);

    /// <summary>Saves the changes.</summary>
    /// <param name="cancellationToken">Cancels the save.</param>
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
