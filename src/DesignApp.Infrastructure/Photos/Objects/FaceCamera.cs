using DesignApp.Application.Objects;

namespace DesignApp.Infrastructure.Photos;

/// <summary>
/// The camera of one photo being stitched into a 360-degree photo (see <see cref="SkiaPanoramaImaging.Stitch"/>): its
/// pixels, which way it looks, and its lens, ready to find where it sees a ray from the 360-degree photo's spot.
/// </summary>
/// <param name="Pixels">The photo's pixels, four bytes each, row by row from the top.</param>
/// <param name="Width">Its width.</param>
/// <param name="Height">Its height.</param>
/// <param name="Turn">The cosine and sine of its turn (yaw).</param>
/// <param name="Tilt">The cosine and sine of its tilt (pitch).</param>
/// <param name="Focal">Its focal length in pixels.</param>
internal sealed record FaceCamera(byte[] Pixels, int Width, int Height, (double Cos, double Sin) Turn, (double Cos, double Sin) Tilt, double Focal)
{
    /// <summary>
    /// How far in from the photo's edge, as a share of its half width or half height, its weight takes to fade in: the
    /// band where it overlaps its neighbours.
    /// </summary>
    private const double Fade = 0.16;

    /// <summary>The camera of a photo.</summary>
    /// <param name="view">Which way the photo looks, and its lens across its height.</param>
    /// <param name="pixels">Its pixels, four bytes each.</param>
    /// <param name="width">Its width.</param>
    /// <param name="height">Its height.</param>
    /// <returns>The camera.</returns>
    public static FaceCamera Of(PanoramaView view, byte[] pixels, int width, int height)
    {
        ArgumentNullException.ThrowIfNull(view);

        var (yaw, pitch) = (view.Yaw * Math.PI / 180, view.Pitch * Math.PI / 180);
        var focal = height / 2.0 / Math.Tan(view.Fov * Math.PI / 360);

        return new FaceCamera(pixels, width, height, (Math.Cos(yaw), Math.Sin(yaw)), (Math.Cos(pitch), Math.Sin(pitch)), focal);
    }

    /// <summary>
    /// Where the photo sees a ray from the spot, undoing <see cref="SkiaPanoramaImaging.Cut"/>'s turn and then its tilt,
    /// and how much it counts there: fully inside, fading to nothing at its edges, so overlapping photos blend.
    /// </summary>
    /// <param name="across">The ray's part towards the 360-degree photo's right.</param>
    /// <param name="up">Its part upwards.</param>
    /// <param name="forward">Its part towards the 360-degree photo's middle.</param>
    /// <returns>The pixel (across and down, between pixels) and its weight, or <c>null</c> when the photo doesn't see it.</returns>
    public (double U, double V, double Weight)? Sees(double across, double up, double forward)
    {
        var (right, ahead) = (across * Turn.Cos - forward * Turn.Sin, across * Turn.Sin + forward * Turn.Cos);
        var (top, deep) = (up * Tilt.Cos - ahead * Tilt.Sin, up * Tilt.Sin + ahead * Tilt.Cos);

        if (deep <= 0)
        {
            return null;
        }

        var (x, y) = (right / deep * Focal, top / deep * Focal);
        var (halfWidth, halfHeight) = (Width / 2.0, Height / 2.0);
        var weight = Edge(1 - Math.Abs(x) / halfWidth) * Edge(1 - Math.Abs(y) / halfHeight);

        return weight <= 0 ? null : (x + halfWidth - 0.5, -y + halfHeight - 0.5, weight);
    }

    /// <summary>A weight that rises smoothly from nothing at the edge to full past the fading band.</summary>
    /// <param name="inside">How far in from the edge, as a share of the half width or height (negative outside).</param>
    private static double Edge(double inside)
    {
        var share = Math.Clamp(inside / Fade, 0, 1);

        return share * share * (3 - 2 * share);
    }
}
