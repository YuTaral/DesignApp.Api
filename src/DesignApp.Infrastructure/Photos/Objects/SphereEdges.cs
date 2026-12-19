using DesignApp.Domain.Objects;
using SkiaSharp;

using static DesignApp.Domain.Constants;

namespace DesignApp.Infrastructure.Photos;

/// <summary>
/// Flare can bow a straight tabletop. Track its visible contrast edge near the projected top silhouette,
/// including when stools hide the bottom. Only move pixels vertically in a narrow band around a trusted edge.
/// </summary>
internal static class SphereEdges
{
    private static readonly string[] Curved = ["round", "oval", "soft", "upholstered", "curved", "circular"];
    private const int Step = 4;
    private const int MinContrast = 21;
    private const int Trials = 3000;
    private const int MaxRegions = 12;

    internal static bool Eligible(PlanItem item) =>
        item.Form == ItemForm.Standard && item.Shape is ItemShape.Table or ItemShape.Box or ItemShape.WallBox &&
        !Curved.Any(term => item.Label.Contains(term, StringComparison.OrdinalIgnoreCase) ||
            item.Style?.Contains(term, StringComparison.OrdinalIgnoreCase) == true);

    /// <summary>Mask IDs are one-based. Reserve the high values for the room surfaces.</summary>
    internal static void Apply(SKBitmap photo, SKBitmap labels, IEnumerable<int> ids)
    {
        int width = photo.Width, height = photo.Height;
        var profiles = new int[]?[256];
        foreach (var id in ids.Where(id => id is > 0 and < 250))
        {
            profiles[id] = new int[width];
        }

        if (profiles.All(p => p is null))
        {
            return;
        }

        var mask = labels.GetPixelSpan();
        for (var y = 0; y < height; y++)
        {
            var row = y * labels.Height / height * labels.Width;
            for (var x = 0; x < width; x++)
            {
                var id = mask[4 * (row + x * labels.Width / width)];
                if (profiles[id] is { } profile && profile[x] == 0)
                {
                    profile[x] = y + 1;
                }
            }
        }

        var occupied = new List<SKRectI>();
        var candidates = profiles.OfType<int[]>().Select(p => (Top: p, Left: Array.FindIndex(p, v => v > 0),
            Right: Array.FindLastIndex(p, v => v > 0))).OrderByDescending(p => p.Right - p.Left);
        foreach (var (top, left, right) in candidates.Take(MaxRegions))
        {
            var span = right - left;
            if (span < .085 * width || span > .28 * width || left < .1 * span || right > width - .1 * span)
            {
                continue;
            }

            var columns = Enumerable.Range(left, span + 1).Where(x => top[x] > 0).ToArray();
            if (columns.Length < .8 * span || columns.Count(x => top[x] > .52 * height) < columns.Length / 2)
            {
                continue;
            }

            var peaks = Peaks(photo, top, columns, left, span);
            if (Fit(peaks, columns.Length, span) is { } track)
            {
                Correct(photo, track, left, span, occupied);
            }
        }
    }

    /// <summary>Look for a continuous darkening at the lip of a work surface. Blur across five columns.</summary>
    private static List<Peak> Peaks(SKBitmap photo, int[] top, int[] columns, int left, int span)
    {
        int width = photo.Width, height = photo.Height;
        var pixels = photo.GetPixelSpan();
        var peaks = new List<Peak>();
        var contrast = new double[height];
        for (var i = 0; i < columns.Length; i += Step)
        {
            var x = columns[i];
            var start = top[x] - (int)(.105 * height);
            var end = top[x] + (int)(.045 * height);
            if (start < 3 || end >= height - 3)
            {
                continue;
            }

            for (var y = start; y < end; y++)
            {
                var center = y * width + x;
                contrast[y] = Light(pixels, center - 2 * width) - Light(pixels, center + 2 * width);
            }

            for (var y = start + 6; y < end - 6; y++)
            {
                if (contrast[y] > MinContrast && IsPeak(contrast, y))
                {
                    peaks.Add(new Peak((x - left) / (double)span, y, x));
                }
            }
        }

        return peaks;
    }

    private static double Light(ReadOnlySpan<byte> pixels, int center)
    {
        var sum = 0;
        for (var i = (center - 2) * 4; i <= (center + 2) * 4; i += 4)
        {
            sum += 77 * pixels[i] + 150 * pixels[i + 1] + 29 * pixels[i + 2];
        }

        return sum / 1280.0;
    }

    private static bool IsPeak(double[] contrast, int y)
    {
        for (var i = 1; i <= 6; i++)
        {
            if (contrast[y - i] >= contrast[y] || contrast[y + i] > contrast[y])
            {
                return false;
            }
        }

        return true;
    }

    private readonly record struct Peak(double T, double Y, int X);
    private readonly record struct Curve(double A, double B, double C)
    {
        public double At(double t) => (A * t + B) * t + C;
    }

    private readonly record struct Track(Curve Fit, int Start, int End);

    /// <summary>Deterministic RANSAC followed by a least-squares fit. Reject gaps and short runs.</summary>
    private static Track? Fit(List<Peak> peaks, int columns, int span)
    {
        if (peaks.Count < 45)
        {
            return null;
        }

        var random = new Random(42);
        var best = default(Curve);
        var support = 0;
        for (var i = 0; i < Trials; i++)
        {
            var p = peaks[random.Next(peaks.Count)];
            var q = peaks[random.Next(peaks.Count)];
            var r = peaks[random.Next(peaks.Count)];
            if (p.X == q.X || q.X == r.X || p.X == r.X ||
                Math.Max(p.T, Math.Max(q.T, r.T)) - Math.Min(p.T, Math.Min(q.T, r.T)) < .47)
            {
                continue;
            }

            var slope = (q.Y - p.Y) / (q.T - p.T);
            var a = ((r.Y - q.Y) / (r.T - q.T) - slope) / (r.T - p.T);
            if (a > 25 || a < -.48 * span)
            {
                continue;
            }

            var b = slope - a * (p.T + q.T);
            var curve = new Curve(a, b, p.Y - (a * p.T + b) * p.T);
            var count = 0;
            foreach (var peak in peaks)
            {
                if (Math.Abs(curve.At(peak.T) - peak.Y) < 2.8)
                {
                    count++;
                }
            }

            if (count > support)
            {
                best = curve;
                support = count;
            }
        }

        if (support * Step < .75 * columns)
        {
            return null;
        }

        Peak[] hits = [];
        for (var i = 0; i < 3; i++)
        {
            hits = peaks.Where(p => Math.Abs(best.At(p.T) - p.Y) < 3).ToArray();
            if (hits.Length * Step < .75 * columns || Refit(hits) is not { } fitted)
            {
                return null;
            }

            best = fitted;
        }

        int start = hits[1].X, end = hits[^2].X;
        return end - start < .72 * span || hits.Zip(hits.Skip(1), (a, b) => b.X - a.X).Max() > .09 * span
            ? null : new Track(best, start, end);
    }

    /// <summary>Solve the two centered normal equations for the linear and quadratic terms.</summary>
    private static Curve? Refit(Peak[] points)
    {
        var t = points.Average(p => p.T);
        var square = points.Average(p => p.T * p.T);
        var y = points.Average(p => p.Y);
        double aa = 0, ab = 0, bb = 0, ay = 0, by = 0;
        foreach (var point in points)
        {
            var a = point.T * point.T - square;
            var b = point.T - t;
            aa += a * a;
            ab += a * b;
            bb += b * b;
            ay += a * (point.Y - y);
            by += b * (point.Y - y);
        }

        var det = aa * bb - ab * ab;
        if (det < 1e-8)
        {
            return null;
        }

        var quadratic = (ay * bb - by * ab) / det;
        var linear = (by * aa - ay * ab) / det;
        return new Curve(quadratic, linear, y - quadratic * square - linear * t);
    }

    /// <summary>A straight line projects to tan(latitude) = a sin(longitude) + b cos(longitude).</summary>
    private static void Correct(SKBitmap photo, Track track, int left, int span, List<SKRectI> occupied)
    {
        var radius = photo.Width / (2 * Math.PI);
        var center = photo.Height / 2;
        double ss = 0, sc = 0, cc = 0, sy = 0, cy = 0;
        for (var x = track.Start; x <= track.End; x++)
        {
            var (sin, cos) = Math.SinCos(x / radius);
            var y = Math.Tan((track.Fit.At((x - left) / (double)span) - center) / radius);
            ss += sin * sin;
            sc += sin * cos;
            cc += cos * cos;
            sy += sin * y;
            cy += cos * y;
        }

        var det = ss * cc - sc * sc;
        var a = (sy * cc - cy * sc) / det;
        var b = (cy * ss - sy * sc) / det;
        var targets = new double[track.End - track.Start + 1];
        var shifts = new double[targets.Length];
        for (var i = 0; i < targets.Length; i++)
        {
            var x = track.Start + i;
            var (sin, cos) = Math.SinCos(x / radius);
            targets[i] = center + radius * Math.Atan(a * sin + b * cos);
            shifts[i] = track.Fit.At((x - left) / (double)span) - targets[i];
        }

        var peak = shifts.Max(v => Math.Abs(v));
        if (peak < 3 || peak > .025 * span)
        {
            return;
        }

        var pad = span / 4;
        var box = new SKRectI(track.Start - pad, (int)targets.Min() - pad, track.End + pad, (int)targets.Max() + pad);
        if (occupied.Any(box.IntersectsWith))
        {
            return;
        }

        occupied.Add(box);
        Blend(photo, box, track.Start, span, targets, shifts);
    }

    /// <summary>Fade the vertical displacement around the edge. Never stretch the rest of the sphere.</summary>
    private static void Blend(SKBitmap photo, SKRectI box, int start, int span, double[] targets, double[] shifts)
    {
        var pixels = photo.GetPixelSpan();
        var column = new byte[photo.Height * 4];
        for (var x = Math.Max(0, box.Left); x < Math.Min(photo.Width, box.Right); x++)
        {
            var i = Math.Clamp(x - start, 0, targets.Length - 1);
            var dx = (x - start - i) / (.09 * span);
            var first = Math.Max(0, box.Top);
            var end = Math.Min(photo.Height, box.Bottom);
            for (var y = first; y < end; y++)
            {
                var dy = (y - targets[i]) / (.12 * span);
                var shift = shifts[i] * Math.Exp(-dx * dx - dy * dy);
                SkiaPanoramaImaging.Blend(pixels, photo.Width, photo.Height, x, y + shift, column.AsSpan(y * 4, 4));
            }

            for (var y = first; y < end; y++)
            {
                column.AsSpan(y * 4, 4).CopyTo(pixels.Slice((y * photo.Width + x) * 4, 4));
            }
        }
    }
}
