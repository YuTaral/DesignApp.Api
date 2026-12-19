using SkiaSharp;

namespace DesignApp.Infrastructure.Photos;

/// <summary>Protects room geometry and object edges when transferring a single photographic detail view.</summary>
internal static class FurnitureMask
{
    /// <summary>Decode only the fixed perspective mask size and resample IDs without interpolating them.</summary>
    internal static byte[]? Read(byte[] data, int width, int height)
    {
        using var encoded = SKData.CreateCopy(data);
        using var codec = SKCodec.Create(encoded);

        if (codec is not { Info.Width: 1024, Info.Height: 1024, EncodedFormat: SKEncodedImageFormat.Png })
        {
            return null;
        }

        using var mask = SKBitmap.Decode(codec);
        using var sized = mask?.Resize(new SKImageInfo(width, height, SKColorType.Rgba8888), new SKSamplingOptions(SKFilterMode.Nearest));

        return sized?.Bytes;
    }

    /// <summary>Feather inward over eight pixels. Strong color disagreement indicates a shifted silhouette.</summary>
    internal static double Weight(byte[] ids, int width, double u, double v, ReadOnlySpan<byte> original, ReadOnlySpan<byte> edit)
    {
        var x = (int)Math.Round(u);
        var y = (int)Math.Round(v);
        const int radius = 8;

        if (x < radius || y < radius || x >= width - radius || y >= ids.Length / (4 * width) - radius)
        {
            return 0;
        }

        var index = 4 * (y * width + x);
        var id = ids[index];

        if (id is 0 or >= Application.Constants.Builder.MaskIds.Floor)
        {
            return 0;
        }

        var difference = Math.Max(Math.Abs(original[0] - edit[0]),
            Math.Max(Math.Abs(original[1] - edit[1]), Math.Abs(original[2] - edit[2])));
        var confidence = Math.Clamp((90 - difference) / 60.0, 0, 1);
        var distance = 1;

        while (distance <= radius)
        {
            var step = 4 * distance;
            if (ids[index - step] != id || ids[index + step] != id ||
                ids[index - step * width] != id || ids[index + step * width] != id)
            {
                break;
            }

            distance++;
        }

        return confidence * (distance - 1) / radius;
    }
}
