using System.Numerics;
using SkiaSharp;

namespace DesignApp.Infrastructure.Photos;

/// <summary>Register nearby photo edges to the measured object silhouettes without bending long, straight edges.</summary>
internal static class SphereAlignment
{
    private const int Cell = 64;
    private const int Search = 12;
    private const int Contrast = 32;

    internal static void Apply(SKBitmap photo, SKBitmap labels)
    {
        var width = photo.Width;
        var height = photo.Height;
        var target = photo.GetPixelSpan();
        var mask = labels.GetPixelSpan();
        var columns = width / Cell + 1;
        var field = new Vector2[columns * (height / Cell + 1)];

        for (var y = Cell; y < height; y += Cell)
        {
            for (var x = Cell; x < width; x += Cell)
            {
                var center = y * width + x;
                var dx = Shift(target, mask, center, 1, width);
                var dy = Shift(target, mask, center, width, 1);

                field[y / Cell * columns + x / Cell] = new Vector2(dx, dy);
            }
        }

        using var original = photo.Copy();
        var source = original.GetPixelSpan();

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var i = y / Cell * columns + x / Cell;
                var t = (x % Cell) / (float)Cell;
                var upper = Vector2.Lerp(field[i], field[i + 1], t);
                var lower = Vector2.Lerp(field[i + columns], field[i + columns + 1], t);
                var offset = Vector2.Lerp(upper, lower, (y % Cell) / (float)Cell);

                if (offset.LengthSquared() > 0.01f)
                {
                    SkiaPanoramaImaging.Blend(source, width, height, x + offset.X, y + offset.Y, target.Slice((y * width + x) * 4, 4));
                }
            }
        }
    }

    /// <summary>Vote along normals. Require independent nearby samples agreeing on a displacement.</summary>
    private static float Shift(ReadOnlySpan<byte> photo, ReadOnlySpan<byte> mask, int center, int step, int along)
    {
        Span<int> votes = stackalloc int[2 * Search + 1];
        var total = 0;

        votes.Clear();

        for (var normal = -Cell / 2; normal < Cell / 2; normal++)
        {
            var run = 0;

            for (var tangent = -Cell / 2; tangent < Cell / 2; tangent += 3)
            {
                var at = center + normal * step + tangent * along;

                if (mask[at * 4] == mask[(at - step) * 4])
                {
                    run = 0;
                    continue;
                }

                // Preserve uninterrupted verticals and horizontals rather than fitting their texture.
                if (++run >= 14)
                {
                    return 0;
                }

                var best = Contrast;
                var shift = 0;

                for (var d = -Search; d <= Search; d++)
                {
                    var p = at + d * step;
                    var score = Math.Abs(photo[(p + step) * 4 + 1] - photo[(p - 2 * step) * 4 + 1]) - 3 * Math.Abs(d);

                    if (score > best)
                    {
                        best = score;
                        shift = d;
                    }
                }

                if (best > Contrast)
                {
                    votes[shift + Search]++;
                    total++;
                }
            }
        }

        for (var i = 1; i < votes.Length - 1; i++)
        {
            var count = votes[i - 1] + votes[i] + votes[i + 1];

            if (count >= 6 && count * 2 > total)
            {
                return 0.72f * (i - Search + (votes[i + 1] - votes[i - 1]) / (float)count);
            }
        }

        return 0;
    }
}
