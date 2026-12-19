using SkiaSharp;

namespace DesignApp.Infrastructure.Photos;

/// <summary>Close the longitude seam in a narrow strip and converge each pole to one colour.</summary>
internal static class SphereClosure
{
    private const int Band = 220;
    private const int Samples = 10;
    private const int Rows = 100;
    private const int Search = 8;

    internal static void Apply(SKBitmap image)
    {
        var width = image.Width;
        var height = image.Height;
        var pixels = image.GetPixelSpan();

        AlignRows(image);
        MatchExposure(pixels, width, height);
        Pole(pixels, width, 0, 1);
        Pole(pixels, width, height - 1, -1);
    }

    /// <summary>Pair nearby horizontal transitions of matching polarity, such as a skirting board across the seam.</summary>
    private static void AlignRows(SKBitmap image)
    {
        var width = image.Width;
        var height = image.Height;
        using var copy = image.Copy();
        var source = copy.GetPixelSpan();
        var target = image.GetPixelSpan();
        var shift = new double[height];
        var support = new double[height];

        for (var y = Search + 2; y < height - Search - 2; y++)
        {
            var edge = Gradient(source, width, y, 0);
            var peak = Math.Abs(edge) * 0.4;
            var delta = 0;

            if (Math.Abs(edge) < 22)
            {
                continue;
            }

            for (var d = -Search; d <= Search; d++)
            {
                var score = Gradient(source, width, y + d, width - Samples) * Math.Sign(edge) - Math.Abs(d);

                if (score > peak)
                {
                    peak = score;
                    delta = d;
                }
            }

            for (var row = Math.Max(0, y - 64); row < Math.Min(height, y + 65); row++)
            {
                var weight = Math.Exp(-(row - y) * (row - y) / 1764.0);

                shift[row] += weight * delta / 2;
                support[row] += weight;
            }
        }

        for (var y = 0; y < height; y++)
        {
            var offset = shift[y] / Math.Max(1, support[y]);

            if (Math.Abs(offset) < 0.1)
            {
                continue;
            }

            for (var x = 0; x < Band; x++)
            {
                var dy = offset * Math.Exp(-x * x / 8649.0);
                var opposite = width - 1 - x;

                SkiaPanoramaImaging.Blend(source, width, height, x, y - dy, target.Slice((y * width + x) * 4, 4));
                SkiaPanoramaImaging.Blend(source, width, height, opposite, y + dy, target.Slice((y * width + opposite) * 4, 4));
            }
        }
    }

    private static int Gradient(ReadOnlySpan<byte> pixels, int width, int y, int x)
    {
        var sum = 0;

        for (var k = 0; k < Samples; k++)
        {
            var i = (y * width + x + k) * 4 + 1;

            sum += pixels[i + 8 * width] - pixels[i - 8 * width];
        }

        return sum / Samples;
    }

    /// <summary>Adjust the slowly varying light field, retaining the grain of the source on each side.</summary>
    private static void MatchExposure(Span<byte> pixels, int width, int height)
    {
        var delta = new double[height];
        Span<int> samples = stackalloc int[Samples];

        for (var c = 0; c < 3; c++)
        {
            for (var y = 0; y < height; y++)
            {
                var row = pixels.Slice(y * width * 4, width * 4);

                for (var x = 0; x < Samples; x++)
                {
                    samples[x] = row[x * 4 + c] - row[(width - 1 - x) * 4 + c];
                }

                samples.Sort();
                delta[y] = (samples[Samples / 2] + samples[Samples / 2 - 1]) / 4.0;
            }

            for (var y = 0; y < height; y++)
            {
                var row = pixels.Slice(y * width * 4, width * 4);
                var low = Average(delta, y, 12);
                var high = Average(delta, y, 1) - low;

                for (var x = 0; x < Band; x++)
                {
                    var i = x * 4 + c;
                    var j = (width - 1 - x) * 4 + c;
                    var amount = x == 0 ? (row[i] - row[j]) / 2.0
                        : low * Math.Exp(-x * x / 13225.0) + high * Math.Exp(-x * x / 576.0);

                    row[i] = Channel(row[i] - amount);
                    row[j] = Channel(row[j] + amount);
                }
            }
        }
    }

    private static double Average(double[] values, int y, int radius)
    {
        var first = Math.Max(0, y - radius);
        var end = Math.Min(values.Length, y + radius + 1);
        var sum = 0.0;

        for (var i = first; i < end; i++)
        {
            sum += values[i];
        }

        return sum / (end - first);
    }

    private static void Pole(Span<byte> pixels, int width, int start, int direction)
    {
        for (var c = 0; c < 3; c++)
        {
            var sum = 0;

            for (var x = 0; x < width; x++)
            {
                sum += pixels[(start * width + x) * 4 + c];
            }

            var mean = sum / (double)width;

            for (var y = 0; y < Rows; y++)
            {
                var weight = Math.Exp(-y * y / 2116.0);

                for (var x = 0; x < width; x++)
                {
                    var i = ((start + y * direction) * width + x) * 4 + c;

                    pixels[i] = Channel(pixels[i] + weight * (mean - pixels[i]));
                }
            }
        }
    }

    private static byte Channel(double value)
    {
        return (byte)Math.Clamp(Math.Round(value), 0, 255);
    }
}
