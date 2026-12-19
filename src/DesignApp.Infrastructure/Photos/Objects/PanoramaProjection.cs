using System.Numerics;
using SkiaSharp;

namespace DesignApp.Infrastructure.Photos;

/// <summary>Rejects photos that cannot be projected using the original 3D camera.</summary>
internal static class PanoramaProjection
{
    private const int ScanWidth = 160;
    private const int ScanHeight = 240;
    private const int EdgeRadius = 2;
    private const int FrameTolerance = 2;
    private const int TileSize = 40;
    private const int MinimumTileEdges = 12;
    private const int MinimumTiles = 3;
    private const float GuideContrast = 18;
    private const float MinimumPhotoContrast = 6;
    private const float MinimumDirection = .82f;
    private const double MinimumCoverage = .55;
    private const double MinimumTileCoverage = .38;
    private const double AspectTolerance = .015;

    /// <summary>Checks outline positions across the whole face, allowing changes to colors and lighting.</summary>
    internal static bool Matches(byte[] photo, byte[] guide)
    {
        if (photo.AsSpan().SequenceEqual(guide))
        {
            return true;
        }

        using var expected = ReadThumbnail(guide, out var guideAspect);
        using var generated = ReadThumbnail(photo, out var photoAspect);

        if (expected is null || generated is null || Math.Abs(photoAspect / guideAspect - 1) > AspectTolerance)
        {
            return false;
        }

        var source = Luminance(expected);
        var target = Luminance(generated);
        var samples = 0;
        var matches = 0;
        var tiles = 0;
        var aligned = 0;

        for (var y = 0; y < ScanHeight; y += TileSize)
        {
            for (var x = 0; x < ScanWidth; x += TileSize)
            {
                var (edges, supported) = ScanTile(source, target, x, y);

                if (edges < MinimumTileEdges)
                {
                    continue;
                }

                tiles++;
                samples += edges;
                matches += supported;
                aligned += supported >= edges * MinimumTileCoverage ? 1 : 0;
            }
        }

        // A single aligned cabinet or window does not justify stitching a face whose room edges moved.
        return tiles >= MinimumTiles && aligned >= tiles * .85 && matches >= samples * MinimumCoverage;
    }

    private static (int Edges, int Supported) ScanTile(byte[] source, byte[] target, int left, int top)
    {
        const int border = EdgeRadius + FrameTolerance;
        var edges = 0;
        var supported = 0;

        for (var y = Math.Max(top, border); y < Math.Min(top + TileSize, ScanHeight - border); y += 2)
        {
            for (var x = Math.Max(left, border); x < Math.Min(left + TileSize, ScanWidth - border); x += 2)
            {
                var edge = Gradient(source, x, y);
                var length = edge.Length();

                if (length < GuideContrast)
                {
                    continue;
                }

                edges++;
                supported += HasEdge(target, x, y, edge / length, length) ? 1 : 0;
            }
        }

        return (edges, supported);
    }

    private static bool HasEdge(byte[] photo, int x, int y, Vector2 direction, float guideContrast)
    {
        for (var dy = -FrameTolerance; dy <= FrameTolerance; dy++)
        {
            for (var dx = -FrameTolerance; dx <= FrameTolerance; dx++)
            {
                var edge = Gradient(photo, x + dx, y + dy);
                var length = edge.Length();

                // A material or lighting change may reverse contrast. The edge must have the same direction.
                if (length >= Math.Max(MinimumPhotoContrast, guideContrast * .28f) &&
                    Math.Abs(Vector2.Dot(edge, direction)) >= length * MinimumDirection)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static Vector2 Gradient(byte[] pixels, int x, int y)
    {
        var i = y * ScanWidth + x;

        return new Vector2(pixels[i + EdgeRadius] - pixels[i - EdgeRadius],
            pixels[i + EdgeRadius * ScanWidth] - pixels[i - EdgeRadius * ScanWidth]);
    }

    private static byte[] Luminance(SKBitmap image)
    {
        return image.Pixels.Select(c => (byte)((54 * c.Red + 183 * c.Green + 19 * c.Blue) >> 8)).ToArray();
    }

    private static SKBitmap? ReadThumbnail(byte[] bytes, out double aspect)
    {
        using var data = SKData.CreateCopy(bytes);
        using var codec = SKCodec.Create(data);
        aspect = 0;

        if (codec is null || codec.Info.Width > 4096 || codec.Info.Height > 4096 || codec.Info.Height == 0)
        {
            return null;
        }

        aspect = codec.Info.Width / (double)codec.Info.Height;
        using var decoded = SKBitmap.Decode(codec);

        return decoded?.Resize(new SKImageInfo(ScanWidth, ScanHeight), new SKSamplingOptions(SKFilterMode.Linear));
    }
}
