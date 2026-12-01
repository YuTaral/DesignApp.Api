namespace DesignApp.Infrastructure.Photos;

/// <summary>Pixel work on masks: where a mask's covered pixels are.</summary>
internal static class MaskPixels
{
    /// <summary>The smallest rectangle holding every pixel a test picks.</summary>
    /// <param name="width">The picture's width.</param>
    /// <param name="height">Its height.</param>
    /// <param name="picks">Whether the pixel at a position (row by row from the top) counts.</param>
    /// <returns>The rectangle (its right and bottom edges just past the last pixels), or <c>null</c> when it picks none.</returns>
    public static PixelRect? Bounds(int width, int height, Func<int, bool> picks)
    {
        var (x0, y0, x1, y1) = (width, height, -1, -1);

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                if (!picks(y * width + x))
                {
                    continue;
                }

                (x0, y0, x1, y1) = (Math.Min(x0, x), Math.Min(y0, y), Math.Max(x1, x), Math.Max(y1, y));
            }
        }

        return x1 < 0 ? null : new PixelRect(x0, y0, x1 + 1, y1 + 1);
    }
}
