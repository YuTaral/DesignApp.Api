using SkiaSharp;

namespace DesignApp.Infrastructure.Photos;

/// <summary>Restores midtone contrast in bright Cycles interiors without clipping whites or moving black.</summary>
internal static class PanoramaExposure
{
    /// <summary>Only the hosted room renderer uses this curve. Normally exposed scenes keep their original pixels.</summary>
    internal static void Adjust(SKBitmap bitmap)
    {
        const int grid = 16;
        var samples = new int[grid * grid];

        for (var row = 0; row < grid; row++)
        {
            for (var col = 0; col < grid; col++)
            {
                var pixel = bitmap.GetPixel((2 * col + 1) * bitmap.Width / (2 * grid), (2 * row + 1) * bitmap.Height / (2 * grid));
                samples[row * grid + col] = (54 * pixel.Red + 183 * pixel.Green + 19 * pixel.Blue) / 256;
            }
        }

        Array.Sort(samples);
        var strength = 0.8 * Math.Clamp((samples[samples.Length / 2] - 200) / 30.0, 0, 1);

        if (strength == 0)
        {
            return;
        }

        var curve = Enumerable.Range(0, 256).Select(i => (byte)Math.Round(i * (1 - strength + strength * Math.Pow(i / 255.0, 3)))).ToArray();
        using var filter = SKColorFilter.CreateTable(Enumerable.Range(0, 256).Select(i => (byte)i).ToArray(), curve, curve, curve);
        using var paint = new SKPaint { ColorFilter = filter, BlendMode = SKBlendMode.Src };
        using var original = bitmap.Copy();
        using var canvas = new SKCanvas(bitmap);
        canvas.DrawBitmap(original, 0, 0, new SKSamplingOptions(), paint);
    }
}
