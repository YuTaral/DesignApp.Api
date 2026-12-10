using DesignApp.Application.Interfaces;
using SkiaSharp;

using static DesignApp.Infrastructure.Constants.Ai.ProductReferences;

namespace DesignApp.Infrastructure.Photos;

/// <summary>Removes colors supported as background on both edges of a product crop.</summary>
internal sealed class SkiaProductCutout : IProductCutout
{
    /// <inheritdoc/>
    public byte[]? Create(byte[] crop)
    {
        using var source = SKBitmap.Decode(crop);

        if (source is null)
        {
            return null;
        }

        var scale = Math.Min(1d, (double)CutoutMaxEdge / Math.Max(source.Width, source.Height));
        var width = (int)Math.Round(source.Width * scale);
        var height = (int)Math.Round(source.Height * scale);

        if (Math.Min(width, height) < CutoutMinEdge)
        {
            return null;
        }

        using var resized = new SKBitmap(width, height);
        using var input = SKImage.FromBitmap(source);

        using (var canvas = new SKCanvas(resized))
        {
            canvas.DrawImage(input, new SKRect(0, 0, width, height), new SKSamplingOptions(SKFilterMode.Linear), null);
            canvas.Flush();
        }

        var pixels = resized.Pixels;
        var edge = Math.Clamp(width / CutoutEdgeDivisor, CutoutMinSamples, CutoutMaxSamples);
        var kept = Mask(pixels, width, height, edge);
        var share = kept / (width * height);

        if (share is < CutoutMinForeground or > CutoutMaxForeground)
        {
            return null;
        }

        resized.Pixels = pixels;
        using var output = SKImage.FromBitmap(resized);
        using var png = output.Encode(SKEncodedImageFormat.Png, PngQuality);

        return png.ToArray();
    }

    /// <summary>Fades matching colors only in rows whose edges agree on the background color.</summary>
    private static double Mask(SKColor[] pixels, int width, int height, int edge)
    {
        var kept = (double)pixels.Length;

        for (var y = 0; y < height; y++)
        {
            var row = pixels.AsSpan(y * width, width);
            var (left, right) = (Median(row[..edge]), Median(row[^edge..]));

            if (!Agree(left, right))
            {
                continue;
            }

            for (var x = 0; x < width; x++)
            {
                var t = (double)x / (width - 1);
                var color = row[x];
                var dist = Distance(color, left.Red + (right.Red - left.Red) * t,
                    left.Green + (right.Green - left.Green) * t, left.Blue + (right.Blue - left.Blue) * t);
                var alpha = Math.Clamp((dist - CutoutBackgroundDistance) / CutoutFade, 0, 1);

                row[x] = color.WithAlpha((byte)Math.Round(byte.MaxValue * alpha));
                kept -= 1 - alpha;
            }
        }

        return kept;
    }

    /// <summary>Allows a brightness gradient on a light wall when both sides retain the same color balance.</summary>
    private static bool Agree(SKColor left, SKColor right)
    {
        var (red, green, blue) = (left.Red - right.Red, left.Green - right.Green, left.Blue - right.Blue);
        var largest = Math.Max(Math.Abs(red), Math.Max(Math.Abs(green), Math.Abs(blue)));
        var mean = (red + green + blue) / 3d;
        var chroma = Math.Max(Math.Abs(red - mean), Math.Max(Math.Abs(green - mean), Math.Abs(blue - mean)));
        var darkest = Math.Min(Math.Min(left.Red, Math.Min(left.Green, left.Blue)), Math.Min(right.Red, Math.Min(right.Green, right.Blue)));

        return largest <= CutoutEdgeAgreement || (largest <= CutoutShadowLimit && darkest >= CutoutLightBackground && chroma <= CutoutChromaTolerance);
    }

    /// <summary>Finds the median channel values at an edge, ignoring isolated fine foreground details.</summary>
    private static SKColor Median(ReadOnlySpan<SKColor> pixels)
    {
        Span<byte> red = stackalloc byte[CutoutMaxSamples];
        Span<byte> green = stackalloc byte[CutoutMaxSamples];
        Span<byte> blue = stackalloc byte[CutoutMaxSamples];
        var count = pixels.Length;

        for (var index = 0; index < count; index++)
        {
            var color = pixels[index];

            (red[index], green[index], blue[index]) = (color.Red, color.Green, color.Blue);
        }

        red[..count].Sort();
        green[..count].Sort();
        blue[..count].Sort();

        return new SKColor(red[count / 2], green[count / 2], blue[count / 2]);
    }

    /// <summary>The maximum channel difference between a pixel and the estimated background.</summary>
    private static double Distance(SKColor pixel, double red, double green, double blue)
    {
        return Math.Max(Math.Abs(pixel.Red - red), Math.Max(Math.Abs(pixel.Green - green), Math.Abs(pixel.Blue - blue)));
    }
}
