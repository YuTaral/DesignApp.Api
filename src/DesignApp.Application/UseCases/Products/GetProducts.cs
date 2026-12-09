using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Domain.Entities;

namespace DesignApp.Application.UseCases;

/// <summary>Use case: list the products everyone shared.</summary>
/// <param name="products">The product database.</param>
public sealed class GetProducts(IProductRepository products)
{
    /// <summary>Lists shared products, by category and name, one page; the page is cut to the limits.</summary>
    /// <param name="query">Which products.</param>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns>The products.</returns>
    public async Task<IReadOnlyList<UploadedProduct>> HandleAsync(ProductQuery query, CancellationToken cancellationToken)
    {
        var limited = query with
        {
            Skip = Math.Max(0, query.Skip),
            Take = Math.Clamp(query.Take, 1, DesignApp.Application.Constants.Products.MaxPageSize),
            Ids = query.Ids?.Take(DesignApp.Application.Constants.Products.MaxIds).ToList(),
        };
        var all = await products.ListAsync(limited, cancellationToken);

        return all;
    }

    /// <summary>Finds one shared product.</summary>
    /// <param name="id">The product's id.</param>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns>The product, or <c>null</c> when there is none.</returns>
    public async Task<UploadedProduct?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var product = await products.FindAnyAsync(id, cancellationToken);

        return product;
    }
}
