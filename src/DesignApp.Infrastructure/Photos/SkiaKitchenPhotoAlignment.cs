using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using SkiaSharp;

namespace DesignApp.Infrastructure.Photos;

/// <summary>Aligns the perspective of a centered kitchen photo by resampling between matched room and island edges.</summary>
internal sealed class SkiaKitchenPhotoAlignment : IKitchenPhotoAlignment
{
    /// <inheritdoc/>
    public byte[]? Align(byte[] photo, byte[] guide, ItemBox island, CancellationToken cancellationToken)
    {
        using var source = Decode(photo);
        using var target = Decode(guide);

        if (source is null || target is null || source.Width != target.Width || source.Height != target.Height)
        {
            return null;
        }

        var measured = KitchenFrame.Find(target, island, true, cancellationToken);
        var photographed = KitchenFrame.Find(source, island, false, cancellationToken);

        if (measured is null || photographed is null || !measured.CanMatch(photographed))
        {
            return null;
        }

        return Resample(source, photographed, measured, cancellationToken);
    }

    private static SKBitmap? Decode(byte[] bytes)
    {
        using var data = SKData.CreateCopy(bytes);
        using var codec = SKCodec.Create(data);

        return codec is null || codec.Info.Width > 2048 || codec.Info.Height > 2048 ? null : SKBitmap.Decode(codec);
    }

    private static byte[] Resample(SKBitmap source, KitchenFrame from, KitchenFrame to, CancellationToken cancellationToken)
    {
        var (width, height) = (source.Width, source.Height);
        // Use the same horizontal transform at every height so vertical cabinets and pendant cords stay vertical.
        var rows = new[] { 0d, to.Ceiling, to.Counter, to.Base, height - 1d };
        var sourceRows = new[] { 0d, from.Ceiling, from.Counter, from.Base, height - 1d };
        var includeWalls = Ordered(from, width) && Ordered(to, width);
        var sourceColumns = Columns(from, width, includeWalls);
        var targetColumns = Columns(to, width, includeWalls);
        var xs = Enumerable.Range(0, width).Select(x => Map(x, targetColumns, sourceColumns)).ToArray();
        var pixels = source.Pixels;
        var moved = new SKColor[pixels.Length];
        var band = 0;

        for (var y = 0; y < height; y++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (y > rows[band + 1])
            {
                band++;
            }

            var progress = (y - rows[band]) / (rows[band + 1] - rows[band]);
            var sy = Lerp(sourceRows[band], sourceRows[band + 1], progress);

            for (var x = 0; x < width; x++)
            {
                moved[y * width + x] = Sample(pixels, width, height, xs[x], sy);
            }
        }

        using var output = new SKBitmap(width, height);
        output.Pixels = moved;
        using var image = SKImage.FromBitmap(output);
        using var encoded = image.Encode(SKEncodedImageFormat.Png, 100);

        return encoded.ToArray();
    }

    private static bool Ordered(KitchenFrame frame, int width)
    {
        const double minimumBand = .025;

        return frame.Left - frame.WallLeft >= width * minimumBand && frame.WallRight - frame.Right >= width * minimumBand;
    }

    private static double[] Columns(KitchenFrame frame, int width, bool includeWalls)
    {
        return includeWalls ? [0d, frame.WallLeft, frame.Left, frame.Right, frame.WallRight, width - 1d]
            : [0d, frame.Left, frame.Right, width - 1d];
    }

    private static double Map(double value, double[] target, double[] source)
    {
        var index = 0;

        while (value > target[index + 1])
        {
            index++;
        }

        return Lerp(source[index], source[index + 1], (value - target[index]) / (target[index + 1] - target[index]));
    }

    private static SKColor Sample(SKColor[] pixels, int width, int height, double x, double y)
    {
        var left = (int)x;
        var top = (int)y;
        var right = Math.Min(width - 1, left + 1);
        var bottom = Math.Min(height - 1, top + 1);
        var (a, b, c, d) = (pixels[top * width + left], pixels[top * width + right], pixels[bottom * width + left], pixels[bottom * width + right]);
        var (u, v) = (x - left, y - top);

        return new SKColor(
            (byte)Math.Round(Lerp(Lerp(a.Red, b.Red, u), Lerp(c.Red, d.Red, u), v)),
            (byte)Math.Round(Lerp(Lerp(a.Green, b.Green, u), Lerp(c.Green, d.Green, u), v)),
            (byte)Math.Round(Lerp(Lerp(a.Blue, b.Blue, u), Lerp(c.Blue, d.Blue, u), v)));
    }

    private static double Lerp(double a, double b, double t)
    {
        return a + (b - a) * t;
    }
}
