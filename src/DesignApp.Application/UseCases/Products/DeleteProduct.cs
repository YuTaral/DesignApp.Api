using DesignApp.Application.Interfaces;

namespace DesignApp.Application.UseCases;

/// <summary>Use case: remove a product the user shared, with its image.</summary>
/// <param name="products">The product database.</param>
/// <param name="storage">Where the image is stored.</param>
/// <param name="currentUser">Whose products may be removed.</param>
public sealed class DeleteProduct(IProductRepository products, IFileStorage storage, ICurrentUser currentUser)
{
    /// <summary>Removes the product and its image. Plans that already hold it keep it: they carry its name, size and color.</summary>
    /// <param name="id">The product.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>False when the user has no such product.</returns>
    public async Task<bool> HandleAsync(Guid id, CancellationToken cancellationToken)
    {
        var product = await products.FindAsync(id, currentUser.Id, cancellationToken);

        if (product is null)
        {
            return false;
        }

        products.Remove(product);
        await products.SaveChangesAsync(cancellationToken);
        await storage.DeleteAsync(product.ImageKey, cancellationToken);

        if (product.SourceKey.Length > 0)
        {
            await storage.DeleteAsync(product.SourceKey, cancellationToken);
        }

        return true;
    }
}
