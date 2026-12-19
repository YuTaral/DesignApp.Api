namespace DesignApp.Application.Objects;

/// <summary>
/// A view cut from a 360-degree photo: which way it looks from the photo's middle, and its lens.
/// </summary>
/// <param name="Yaw">The turn, in degrees: 0 faces the photo's middle, right is positive.</param>
/// <param name="Pitch">The tilt, in degrees: up is positive.</param>
/// <param name="Fov">The lens across the view's height, in degrees.</param>
public sealed record PanoramaView(double Yaw, double Pitch, double Fov)
{
    /// <summary>
    /// All headings up to a half-turn either way are valid, including views across the rear seam.
    /// </summary>
    public bool IsAllowed =>
        double.IsFinite(Yaw) && double.IsFinite(Pitch) && double.IsFinite(Fov)
        && Fov >= Constants.Panoramas.MinFov && Fov <= Constants.Panoramas.MaxFov && Math.Abs(Pitch) <= MaxTilt(Fov) + Constants.Panoramas.Rounding
        && Math.Abs(Yaw) <= Constants.Panoramas.MaxYaw;

    /// <summary>
    /// The furthest a view with this lens may tilt up or down: straight up and down, where every point of the seam meets,
    /// stay out of it by the seam's margin.
    /// </summary>
    /// <param name="fov">The lens across the view's height, in degrees.</param>
    /// <returns>The tilt, in degrees.</returns>
    public static double MaxTilt(double fov)
    {
        return Math.Min(Constants.Panoramas.MaxPitch, Constants.Panoramas.StraightUp - fov / 2 - Constants.Panoramas.SeamMargin);
    }
}
