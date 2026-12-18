using DesignApp.Application.Objects;
using SkiaSharp;

namespace DesignApp.Infrastructure.Photos;

/// <summary>Visible rear-wall and island edges in one front-facing image, in source pixels.</summary>
internal sealed record KitchenFrame(double Ceiling, double WallLeft, double WallRight, double Counter, double Base, double Left, double Right)
{
    private const int ScanWidth = 512;
    private const int ScanHeight = 384;
    private const double MinSide = 7;

    /// <summary>Reject poorly supported or extreme differences instead of stretching an ambiguous photo.</summary>
    internal bool CanMatch(KitchenFrame other)
    {
        var islandScale = (Right - Left) / (other.Right - other.Left);
        var wallScale = (WallRight - WallLeft) / (other.WallRight - other.WallLeft);
        var depthScale = (Base - Counter) / (other.Base - other.Counter);

        return islandScale is >= .61 and <= 1.33 && wallScale is >= .64 and <= 1.4 && depthScale is >= .50 and <= 1.55;
    }

    /// <summary>Finds corresponding straight edges using low-resolution luminance and the projected island as a search region.</summary>
    internal static KitchenFrame? Find(SKBitmap image, ItemBox island, bool guide, CancellationToken cancellationToken)
    {
        var data = Luminance(image);
        var top = island.Top * ScanHeight;
        var bottom = island.Bottom * ScanHeight;
        var left = island.Left * ScanWidth;
        var right = island.Right * ScanWidth;

        if (right - left < .2 * ScanWidth || top < .30 * ScanHeight || bottom > .92 * ScanHeight || bottom - top < .09 * ScanHeight)
        {
            return null;
        }

        var wall = FindCeiling(data, cancellationToken);

        if (wall.Score < 26)
        {
            return null;
        }

        var (l, r, faceScore) = guide ? ((int)Math.Round(left), (int)Math.Round(right), MinSide * 2) : FindSides(data, left, right, top, bottom);
        var front = Peak(top + (guide ? 1 : -13), top + (guide ? 16 : 29), y => Horizontal(data, y, l + 6, r - 6) - Math.Abs(y - top) * .24);
        var baseEdge = guide ? ((int)Math.Round(bottom), 12d) :
            Peak(bottom - 25, Math.Min(bottom + 26, ScanHeight - 4), y => Horizontal(data, y, l + 6, r - 6) - Math.Abs(y - bottom) * .12);

        if (faceScore < MinSide * 2 || front.Score < 9 || baseEdge.Item2 < 7 || baseEdge.Item1 - front.At < 22 || front.At - wall.Y < 25)
        {
            return null;
        }

        var (sx, sy) = (image.Width / (double)ScanWidth, image.Height / (double)ScanHeight);

        return new KitchenFrame(wall.Y * sy, wall.Left * sx, wall.Right * sx, front.At * sy, baseEdge.Item1 * sy, l * sx, r * sx);
    }

    private static byte[] Luminance(SKBitmap image)
    {
        using var sample = image.Resize(new SKImageInfo(ScanWidth, ScanHeight), new SKSamplingOptions(SKFilterMode.Linear));

        return sample.Pixels.Select(c => (byte)((54 * c.Red + 183 * c.Green + 19 * c.Blue) >> 8)).ToArray();
    }

    private static (int Left, int Right, double Score) FindSides(byte[] data, double left, double right, double top, double bottom)
    {
        var from = top + (bottom - top) * .22;
        var to = bottom - (bottom - top) * .14;
        var edges = Enumerable.Range(4, ScanWidth - 8)
            .Select(x => Mean(from, to, y => Math.Min(18, Vertical(data, x, y)))).ToArray();
        var best = (Left: 0, Right: 0, Score: 0d);
        var maxShift = ScanWidth * .10;

        for (var l = Math.Max(5, (int)(left - maxShift)); l <= left + maxShift; l++)
        {
            for (var r = Math.Max(l + 102, (int)(right - maxShift)); r <= Math.Min(ScanWidth - 5, right + maxShift); r++)
            {
                var score = edges[l - 4] + edges[r - 4];
                var match = score - .28 * Math.Abs(l + r - left - right) - .08 * (Math.Abs(l - left) + Math.Abs(r - right));

                if (match > best.Score)
                {
                    best = (l, r, match);
                }
            }
        }

        return best;
    }

    private static (int Left, int Right, int Y, double Score) FindCeiling(byte[] data, CancellationToken cancellationToken)
    {
        var best = (Left: 0, Right: 0, Y: 0, Score: 0d);

        for (var y = 33; y <= 111; y++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var center = Mean(176, 336, x => Math.Min(15, HorizontalPixel(data, x, y)));

            if (center < 3)
            {
                continue;
            }

            var left = Peak(44, 168, x => Corner(data, x, y, -1));
            var right = Peak(344, 468, x => Corner(data, x, y, 1));
            var score = center + left.Score + right.Score - .14 * Math.Abs(left.At + right.At - ScanWidth);

            if (score > best.Score && left.Score > 8 && right.Score > 8)
            {
                best = (left.At, right.At, y, score);
            }
        }

        return best;
    }

    private static double Corner(byte[] data, int x, int y, int direction)
    {
        var diagonal = 0d;

        for (var slope = .24; slope <= .76; slope += .08)
        {
            var limit = Math.Min(70, direction < 0 ? x - 2 : ScanWidth - x - 3);
            var score = Mean(6, limit, n => Math.Min(18, HorizontalPixel(data, x + direction * n, Math.Max(3, (int)Math.Round(y - n * slope)))));
            diagonal = Math.Max(diagonal, score);
        }

        return diagonal + .6 * Mean(y + 5, y + 38, n => Math.Min(18, Vertical(data, x, n)));
    }

    private static (int At, double Score) Peak(double first, double last, Func<int, double> score)
    {
        var best = (At: 0, Score: double.NegativeInfinity);

        for (var i = (int)Math.Round(first); i <= last; i++)
        {
            var value = score(i);

            if (value > best.Score)
            {
                best = (i, value);
            }
        }

        return best;
    }

    private static double Mean(double first, double last, Func<int, double> sample)
    {
        var sum = 0d;
        var count = 0;

        for (var i = (int)Math.Round(first); i <= last; i += 2)
        {
            sum += sample(i);
            count++;
        }

        return count == 0 ? 0 : sum / count;
    }

    private static double Horizontal(byte[] data, int y, int left, int right)
    {
        return Math.Abs(Mean(left, right, x => data[(y + 2) * ScanWidth + x] - data[(y - 2) * ScanWidth + x]));
    }

    private static int HorizontalPixel(byte[] data, int x, int y)
    {
        return Math.Abs(data[(y + 2) * ScanWidth + x] - data[(y - 2) * ScanWidth + x]);
    }

    private static int Vertical(byte[] data, int x, int y)
    {
        return Math.Abs(data[y * ScanWidth + x + 3] - data[y * ScanWidth + x - 3]);
    }
}
