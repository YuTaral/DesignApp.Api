using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Domain.Entities;

namespace DesignApp.Application.Helpers;

/// <summary>Reads the marked images of uploaded products for a new view's appearance references.</summary>
/// <param name="products">The shared product catalog.</param>
/// <param name="storage">The marked product images.</param>
/// <param name="sheets">Packs appearance references and assigns them to this view's boxes.</param>
public sealed class UploadedPhotoReferences(IProductRepository products, IFileStorage storage, IProductReferenceSheet sheets)
{
    /// <summary>Uses the current shot's visible uploaded products. Deleted products have no reference.</summary>
    /// <param name="plan">The room.</param>
    /// <param name="boxes">The target boxes retained in the shot.</param>
    /// <param name="layout">The corresponding placement instructions.</param>
    /// <param name="cancellationToken">Cancels reads.</param>
    /// <returns>The sheet when marked images were available.</returns>
    public async Task<ProductReferenceSheet?> BuildAsync(RoomPlan plan, IReadOnlyList<ItemBox> boxes, IReadOnlyList<LayoutBox> layout,
        CancellationToken cancellationToken)
    {
        var visible = boxes.Select((box, index) => (Box: box, Layout: index, Product: plan.Items[box.Item].ProductId))
            .Where(item => item.Product.HasValue)
            .OrderByDescending(item => (item.Box.Right - item.Box.Left) * (item.Box.Bottom - item.Box.Top))
            .Take(Constants.Builder.Prompt.MaxUploadReferences).ToArray();

        if (visible.Length == 0)
        {
            return null;
        }

        var ids = visible.Select(item => item.Product!.Value).Distinct().ToArray();
        var catalog = await products.ListAsync(new ProductQuery(null, ids, 0, ids.Length), cancellationToken);
        var images = new Dictionary<Guid, byte[]>();
        var candidates = new Dictionary<int, byte[]>();

        foreach (var product in catalog)
        {
            await using var file = await storage.OpenReadAsync(product.ImageKey, cancellationToken);

            if (file is null)
            {
                continue;
            }

            using var content = new MemoryStream();
            await file.Content.CopyToAsync(content, cancellationToken);
            images.Add(product.Id, content.ToArray());
        }

        foreach (var item in visible)
        {
            if (images.TryGetValue(item.Product!.Value, out var image))
            {
                candidates.Add(item.Layout, image);
            }
        }

        return sheets.BuildUploads(candidates, layout);
    }
}
