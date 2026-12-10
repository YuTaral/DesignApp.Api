using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using SkiaSharp;

using static DesignApp.Infrastructure.Constants.Ai.ProductReferences;

namespace DesignApp.Infrastructure.Photos;

/// <summary>Packs product crops into a neutral sheet. Target positions stay in the current camera view.</summary>
/// <param name="cutouts">Uses the same foreground image as the 3D preview.</param>
internal sealed class SkiaProductReferenceSheet(IProductCutout cutouts) : IProductReferenceSheet
{
    /// <summary>Builds a sheet with the standard product cutout processor.</summary>
    internal SkiaProductReferenceSheet() : this(new SkiaProductCutout())
    {
    }

    /// <inheritdoc/>
    public ProductReferenceSheet? Build(byte[] photo, IReadOnlyList<LayoutBox> target, IReadOnlyList<ItemBox> source)
    {
        if (target.Count == 0 || source.Count == 0)
        {
            return null;
        }

        using var bitmap = SKBitmap.Decode(photo);

        if (bitmap is null)
        {
            return null;
        }

        var eligible = target.Select((box, index) => (Box: box, Index: index))
            .Where(item => item.Box.FromReference is { } bounds && Usable(bounds, bitmap.Width, bitmap.Height, source))
            .OrderByDescending(item => (item.Box.Right - item.Box.Left) * (item.Box.Bottom - item.Box.Top))
            .Take(MaxProducts).ToArray();

        var crops = eligible.Select(item => (item.Index, Bitmap: bitmap, Rect: Pixels(item.Box.FromReference!, bitmap))).ToArray();

        return Pack(crops, target);
    }

    /// <inheritdoc/>
    public ProductReferenceSheet? BuildUploads(IReadOnlyDictionary<int, byte[]> images, IReadOnlyList<LayoutBox> target)
    {
        var crops = new List<(int Index, SKBitmap Bitmap, SKRect Rect)>();

        try
        {
            foreach (var (index, image) in images.Take(MaxProducts))
            {
                if (SKBitmap.Decode(cutouts.Create(image) ?? image) is { } bitmap)
                {
                    crops.Add((index, bitmap, new SKRect(0, 0, bitmap.Width, bitmap.Height)));
                }
            }

            return Pack(crops, target);
        }
        finally
        {
            foreach (var crop in crops)
            {
                crop.Bitmap.Dispose();
            }
        }
    }

    /// <summary>Packs crops on a neutral sheet and remaps each reference without changing its target.</summary>
    private static ProductReferenceSheet? Pack(IReadOnlyList<(int Index, SKBitmap Bitmap, SKRect Rect)> crops, IReadOnlyList<LayoutBox> target)
    {
        if (crops.Count == 0)
        {
            return null;
        }

        var columns = (int)Math.Ceiling(Math.Sqrt(crops.Count));
        var rows = (crops.Count + columns - 1) / columns;
        var width = columns * CellSize;
        var height = rows * CellSize;
        var layout = target.Select(box => box with { FromReference = null }).ToArray();

        using var sheet = new SKBitmap(width, height);
        using var canvas = new SKCanvas(sheet);
        canvas.Clear(SKColors.White);

        for (var index = 0; index < crops.Count; index++)
        {
            var (targetIndex, bitmap, crop) = crops[index];
            var scale = (CellSize - 2f * Margin) / Math.Max(crop.Width, crop.Height);
            var (x, y) = ((index % columns + 0.5f) * CellSize, (index / columns + 0.5f) * CellSize);
            var (halfWidth, halfHeight) = (crop.Width * scale / 2, crop.Height * scale / 2);
            var placed = new SKRect(x - halfWidth, y - halfHeight, x + halfWidth, y + halfHeight);
            using var image = SKImage.FromBitmap(bitmap);

            canvas.DrawImage(image, crop, placed, new SKSamplingOptions(SKFilterMode.Linear), null);
            layout[targetIndex] = layout[targetIndex] with
            {
                FromReference = new SourceBox(placed.Left / width, placed.Top / height, placed.Right / width, placed.Bottom / height),
            };
        }

        canvas.Flush();
        using var result = SKImage.FromBitmap(sheet);
        using var encoded = result.Encode(SKEncodedImageFormat.Png, PngQuality);

        return new ProductReferenceSheet(encoded.ToArray(), layout);
    }

    /// <summary>Converts a normalized reference rectangle into source image pixels.</summary>
    private static SKRect Pixels(SourceBox box, SKBitmap bitmap)
    {
        return new SKRect((float)(box.Left * bitmap.Width), (float)(box.Top * bitmap.Height),
            (float)(box.Right * bitmap.Width), (float)(box.Bottom * bitmap.Height));
    }

    /// <summary>Rejects edge-clipped, tiny, and substantially overlapping crops.</summary>
    private static bool Usable(SourceBox box, int width, int height, IReadOnlyList<ItemBox> source)
    {
        var cropWidth = box.Right - box.Left;
        var cropHeight = box.Bottom - box.Top;
        var area = cropWidth * cropHeight;

        if (box.Left <= EdgeMargin || box.Top <= EdgeMargin || box.Right >= 1 - EdgeMargin || box.Bottom >= 1 - EdgeMargin
            || cropWidth * width < MinPixels || cropHeight * height < MinPixels)
        {
            return false;
        }

        // Skip the single matching source. A second box at those coordinates is an overlapping product.
        var own = source.FirstOrDefault(other => box.Left == other.Left && box.Top == other.Top &&
            box.Right == other.Right && box.Bottom == other.Bottom);

        return !source.Any(other => !ReferenceEquals(other, own) &&
            Math.Max(0, Math.Min(box.Right, other.Right) - Math.Max(box.Left, other.Left)) *
            Math.Max(0, Math.Min(box.Bottom, other.Bottom) - Math.Max(box.Top, other.Top)) > area * MaxOverlap);
    }
}
