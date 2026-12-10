using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using SkiaSharp;

using static DesignApp.Infrastructure.Constants.Ai.ProductReferences;

namespace DesignApp.Infrastructure.Photos;

/// <summary>Packs product crops into a neutral sheet. Target positions stay in the current camera view.</summary>
internal sealed class SkiaProductReferenceSheet : IProductReferenceSheet
{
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

        if (eligible.Length == 0)
        {
            return null;
        }

        var columns = (int)Math.Ceiling(Math.Sqrt(eligible.Length));
        var rows = (eligible.Length + columns - 1) / columns;
        var width = columns * CellSize;
        var height = rows * CellSize;
        var layout = target.Select(box => box with { FromReference = null }).ToArray();

        using var sheet = new SKBitmap(width, height);
        using var canvas = new SKCanvas(sheet);
        using var image = SKImage.FromBitmap(bitmap);
        canvas.Clear(SKColors.White);

        for (var index = 0; index < eligible.Length; index++)
        {
            var (box, targetIndex) = eligible[index];
            var from = box.FromReference!;
            var crop = new SKRect((float)(from.Left * bitmap.Width), (float)(from.Top * bitmap.Height),
                (float)(from.Right * bitmap.Width), (float)(from.Bottom * bitmap.Height));
            var scale = (CellSize - 2f * Margin) / Math.Max(crop.Width, crop.Height);
            var (x, y) = ((index % columns + 0.5f) * CellSize, (index / columns + 0.5f) * CellSize);
            var (halfWidth, halfHeight) = (crop.Width * scale / 2, crop.Height * scale / 2);
            var placed = new SKRect(x - halfWidth, y - halfHeight, x + halfWidth, y + halfHeight);

            canvas.DrawImage(image, crop, placed, new SKSamplingOptions(SKFilterMode.Linear), null);
            layout[targetIndex] = box with
            {
                FromReference = new SourceBox(placed.Left / width, placed.Top / height, placed.Right / width, placed.Bottom / height),
            };
        }

        canvas.Flush();
        using var result = SKImage.FromBitmap(sheet);
        using var encoded = result.Encode(SKEncodedImageFormat.Png, PngQuality);

        return new ProductReferenceSheet(encoded.ToArray(), layout);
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
