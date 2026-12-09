using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Domain.Entities;
using DesignApp.Domain.Exceptions;

namespace DesignApp.Application.UseCases;

/// <summary>Use case: change a product the user shared: what they say about it, which part of its photo it is, and (when sent) its crop and photo.</summary>
/// <param name="photoProcessor">Validates and normalizes the images.</param>
/// <param name="storage">Where the images are stored.</param>
/// <param name="products">The product database.</param>
/// <param name="currentUser">Whose products may be changed.</param>
/// <param name="clock">Supplies the time of the change (replaceable in tests).</param>
public sealed class UpdateProduct(IPhotoProcessor photoProcessor, IFileStorage storage, IProductRepository products, ICurrentUser currentUser, TimeProvider clock)
{
    /// <summary>Changes the product, storing a new crop and photo over the old ones when sent.</summary>
    /// <param name="id">The product.</param>
    /// <param name="image">The new cropped image, when it changed.</param>
    /// <param name="source">The photo it was marked on, when it is sent again (a product shared before photos were kept has none until it is).</param>
    /// <param name="product">What the user says about it now.</param>
    /// <param name="cancellationToken">Cancels the change.</param>
    /// <returns>The product, or a failure the user can read (also when the user has no such product).</returns>
    public async Task<Result<UploadedProduct>> HandleAsync(Guid id, Stream? image, Stream? source, NewProduct product, CancellationToken cancellationToken)
    {
        var found = await products.FindAsync(id, currentUser.Id, cancellationToken);

        if (found is null)
        {
            return Result.Failure<UploadedProduct>(DesignApp.Domain.Constants.Messages.ProductMissing);
        }

        var processed = image is null ? null : photoProcessor.Process(image, Constants.Products.MinImageEdge);
        var marked = source is null ? null : photoProcessor.Process(source);

        if (processed is { Succeeded: false })
        {
            return Result.Failure<UploadedProduct>(processed.Error);
        }

        if (marked is { Succeeded: false })
        {
            return Result.Failure<UploadedProduct>(marked.Error);
        }

        try
        {
            found.Edit(product.Name, product.Category, product.Shape, product.Width, product.Depth, product.Height, product.Color, product.Material, product.Notes,
                product.Selection, clock.GetUtcNow());
        }
        catch (DomainException invalid)
        {
            return Result.Failure<UploadedProduct>(invalid.Message);
        }

        if (processed is not null)
        {
            using var content = new MemoryStream(processed.Value.Content, writable: false);

            await storage.SaveAsync(found.ImageKey, content, Constants.ContentTypes.Jpeg, cancellationToken);
        }

        if (marked is not null)
        {
            var sourceKey = Constants.Products.SourceKey(found.Id);
            using var original = new MemoryStream(marked.Value.Content, writable: false);

            await storage.SaveAsync(sourceKey, original, Constants.ContentTypes.Jpeg, cancellationToken);
            found.KeepSource(sourceKey);
        }

        await products.SaveChangesAsync(cancellationToken);

        return found;
    }
}
