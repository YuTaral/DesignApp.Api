using System.Numerics;

namespace DesignApp.Infrastructure.Photos;

/// <summary>Checks that strong edges in the guide still have support at the same positions in the generated image.</summary>
internal static class PhotoGuideAlignment
{
    private const int EdgeRadius = 4;
    private const int SampleStride = 4;
    private const int MinEdgeSamples = 32;
    private const float GuideContrastSquared = 20 * 20;
    private const float MinRelativeContrastSquared = 0.4f * 0.4f;
    private const float MinContrastDirection = 0.5f;
    private const double MinMatchingShare = 0.13;

    /// <summary>Keeps projective masks from painting new silhouettes over a shifted or reframed still.</summary>
    public static bool CanApplyMasks(PhotoPixels pixels)
    {
        var (acrossSamples, acrossMatches) = CountEdges(pixels, 1, pixels.Width - 2 * EdgeRadius, pixels.Height);
        var (downSamples, downMatches) = CountEdges(pixels, pixels.Width, pixels.Width, pixels.Height - 2 * EdgeRadius);
        var total = acrossSamples + downSamples;

        return total >= MinEdgeSamples && acrossMatches + downMatches >= total * MinMatchingShare;
    }

    /// <summary>Samples the contrast across each edge along one axis using the same two positions in both images.</summary>
    private static (int Samples, int Matches) CountEdges(PhotoPixels pixels, int step, int width, int height)
    {
        var samples = 0;
        var matches = 0;

        for (var y = 0; y < height; y += SampleStride)
        {
            for (var x = 0; x < width; x += SampleStride)
            {
                var start = (y * pixels.Width + x) * 3;
                var end = start + step * 2 * EdgeRadius * 3;
                var guideEdge = ColorDelta(pixels.Guide, start, end);
                var contrast = guideEdge.LengthSquared();

                if (contrast < GuideContrastSquared)
                {
                    continue;
                }

                samples++;

                var photoEdge = ColorDelta(pixels.Photo, start, end);
                var photoContrast = photoEdge.LengthSquared();

                if (photoContrast >= contrast * MinRelativeContrastSquared &&
                    Vector3.Dot(guideEdge, photoEdge) >= MinContrastDirection * MathF.Sqrt(contrast * photoContrast))
                {
                    matches++;
                }
            }
        }

        return (samples, matches);
    }

    /// <summary>The signed change along the Lab axes, so a nearby unrelated texture edge does not count as a match.</summary>
    private static Vector3 ColorDelta(float[] lab, int a, int b) => new(lab[a] - lab[b], lab[a + 1] - lab[b + 1], lab[a + 2] - lab[b + 2]);
}
