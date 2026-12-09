using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Domain.Entities;
using DesignApp.Domain.Exceptions;

using static DesignApp.Domain.Constants;

namespace DesignApp.Application.UseCases;

/// <summary>Use case: share a product the user marked on a photo, from its cropped image.</summary>
/// <param name="photoProcessor">Validates and normalizes the image.</param>
/// <param name="storage">Where the image is stored.</param>
/// <param name="products">The product database.</param>
/// <param name="currentUser">Who uploads the product.</param>
/// <param name="clock">Supplies the upload time (replaceable in tests).</param>
public sealed class UploadProduct(IPhotoProcessor photoProcessor, IFileStorage storage, IProductRepository products, ICurrentUser currentUser, TimeProvider clock)
{
    /// <summary>
    /// Processes the image, stores it and saves the product. Removes the image again if the save fails.
    /// </summary>
    /// <param name="image">The cropped image's bytes.</param>
    /// <param name="source">The photo it was marked on.</param>
    /// <param name="product">What the user says about it.</param>
    /// <param name="cancellationToken">Cancels the upload.</param>
    /// <returns>The new product, or a failure the user can read.</returns>
    public async Task<Result<UploadedProduct>> HandleAsync(Stream image, Stream source, NewProduct product, CancellationToken cancellationToken)
    {
        if (!currentUser.IsSignedIn)
        {
            return Result.Failure<UploadedProduct>(Constants.Messages.ProductSignIn);
        }

        var uploaded = await products.CountByOwnerAsync(currentUser.Id, cancellationToken);

        if (uploaded >= Products.MaxPerOwner)
        {
            return Result.Failure<UploadedProduct>(Constants.Messages.ProductLimit);
        }

        var processed = photoProcessor.Process(image, Constants.Products.MinImageEdge);

        if (!processed.Succeeded)
        {
            return Result.Failure<UploadedProduct>(processed.Error);
        }

        var marked = photoProcessor.Process(source);

        if (!marked.Succeeded)
        {
            return Result.Failure<UploadedProduct>(marked.Error);
        }

        var photo = processed.Value;
        var sourcePhoto = marked.Value;
        var now = clock.GetUtcNow();
        var id = Guid.CreateVersion7(now);
        var imageKey = Constants.Products.ImageKey(id);
        var sourceKey = Constants.Products.SourceKey(id);
        UploadedProduct made;

        try
        {
            made = UploadedProduct.Create(id, currentUser.Id, product.Name, product.Category, product.Shape, product.Width, product.Depth, product.Height, product.Color,
                product.Material, product.Notes, imageKey, sourceKey, product.Selection, now);
        }
        catch (DomainException invalid)
        {
            return Result.Failure<UploadedProduct>(invalid.Message);
        }

        using (var content = new MemoryStream(photo.Content, writable: false))
        {
            await storage.SaveAsync(imageKey, content, Constants.ContentTypes.Jpeg, cancellationToken);
        }

        using (var original = new MemoryStream(sourcePhoto.Content, writable: false))
        {
            await storage.SaveAsync(sourceKey, original, Constants.ContentTypes.Jpeg, cancellationToken);
        }

        products.Add(made);

        try
        {
            await products.SaveChangesAsync(cancellationToken);
        }
        catch (Exception saveError)
        {
            // Don't leave an orphaned image behind when the product can't be saved.
            try
            {
                await storage.DeleteAsync(imageKey, CancellationToken.None);
                await storage.DeleteAsync(sourceKey, CancellationToken.None);
            }
            catch (Exception cleanupError)
            {
                throw new AggregateException(saveError, cleanupError);
            }

            throw;
        }

        return made;
    }
}
