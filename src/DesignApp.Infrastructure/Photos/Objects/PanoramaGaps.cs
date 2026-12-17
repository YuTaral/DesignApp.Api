namespace DesignApp.Infrastructure.Photos;

/// <summary>
/// Fills the parts of a stitched 360-degree photo that no photo sees (the middle of the ceiling and of the floor, above
/// and below the level photos) with the colors at their edges, fading to the ceiling's and the floor's average color.
/// </summary>
internal static class PanoramaGaps
{
    /// <summary>How many columns on each side an edge color is averaged over, as a share of the width (so cut-off objects don't streak).</summary>
    private const double Spread = 1 / 32.0;

    /// <summary>Fills the gaps, which are the pixels still fully transparent.</summary>
    /// <param name="colors">The photo's pixels, four bytes each (the last one alpha), row by row from the top.</param>
    /// <param name="width">Its width.</param>
    /// <param name="height">Its height.</param>
    public static void Fill(byte[] colors, int width, int height)
    {
        var top = new int[width];
        var bottom = new int[width];

        for (var x = 0; x < width; x++)
        {
            top[x] = Enumerable.Range(0, height).FirstOrDefault(y => colors[(y * width + x) * 4 + 3] > 0, -1);
            bottom[x] = Enumerable.Range(0, height).Reverse().FirstOrDefault(y => colors[(y * width + x) * 4 + 3] > 0, -1);
        }

        if (top.Contains(-1))
        {
            return;
        }

        FillEnd(colors, width, height, top, true);
        FillEnd(colors, width, height, bottom, false);
    }

    /// <summary>Fills one end, from each column's edge to the pole.</summary>
    /// <param name="colors">The photo's pixels.</param>
    /// <param name="width">Its width.</param>
    /// <param name="height">Its height.</param>
    /// <param name="edge">Each column's first seen row from that end.</param>
    /// <param name="up">Whether it is the top end.</param>
    private static void FillEnd(byte[] colors, int width, int height, int[] edge, bool up)
    {
        var reach = Math.Max(1, (int)(width * Spread));
        var edges = new double[width, 4];
        var average = new double[4];

        for (var x = 0; x < width; x++)
        {
            for (var dx = -reach; dx <= reach; dx++)
            {
                var column = ((x + dx) % width + width) % width;

                for (var c = 0; c < 4; c++)
                {
                    edges[x, c] += colors[(edge[column] * width + column) * 4 + c] / (2.0 * reach + 1);
                }
            }

            for (var c = 0; c < 4; c++)
            {
                average[c] += edges[x, c] / width;
            }
        }

        for (var x = 0; x < width; x++)
        {
            var gap = up ? edge[x] : height - 1 - edge[x];

            for (var step = 1; step <= gap; step++)
            {
                var y = up ? edge[x] - step : edge[x] + step;
                var share = (double)step / gap;
                var blend = share * share * (3 - 2 * share);

                for (var c = 0; c < 4; c++)
                {
                    colors[(y * width + x) * 4 + c] = (byte)Math.Round(edges[x, c] + (average[c] - edges[x, c]) * blend);
                }
            }
        }
    }
}
