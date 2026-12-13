using DesignApp.Application.Objects;

using C = DesignApp.Application.Constants.Builder.Camera;
using P = DesignApp.Application.Constants.Builder.Prompt;

namespace DesignApp.Application.Helpers;

/// <summary>
/// The 3D view's camera as the photo sees the room: across the room from the middle of the far wall (the wall in view),
/// a little in front of the near wall, at eye height, looking level at the far wall through a wide lens that shows the
/// room's whole width from halfway there, its picture cut from the lower part of a taller frame. It tells which points the picture shows, so the prompt describes only what is in the render (an object
/// beside or behind the camera that the prompt still named was drawn anyway, as something else). Where it stands, how
/// it is turned and its lens come from its place (<see cref="CameraPlace"/>), such as a near corner or a photo's spot.
/// </summary>
/// <remarks>The same camera as <c>scene-3d.ts</c> in DesignApp.Web; lengths in centimetres.</remarks>
public sealed class PlanCamera
{
    private readonly double _middle;
    private readonly double _stand;
    private readonly double _eye;
    private readonly double _across;
    private readonly double _below;
    private readonly double _above;
    private readonly double _sin;
    private readonly double _cos;

    /// <summary>The camera for a room seen this way.</summary>
    /// <param name="across">From the photo's left wall to its right wall.</param>
    /// <param name="height">From the floor to the ceiling.</param>
    /// <param name="pose">Where it stands, how it is turned and its lens.</param>
    /// <param name="opening">The near wall's distance from the far wall and the clear half-width centred on the camera.</param>
    public PlanCamera(double across, double height, CameraPose pose, (double Distance, double HalfWidth)? opening = null)
    {
        ArgumentNullException.ThrowIfNull(pose);
        // The lens fitted so the room's whole width shows from part of the way to the far wall, kept in a wide lens's range.
        var fit = 2 * Math.Atan(across / 2 / Math.Max(C.MinFitDistance, pose.Stand * C.FitDepthShare)) * 180 / Math.PI;
        var horizontal = (pose.Fov ?? Math.Clamp(fit, C.MinFov, C.MaxFov)) * Math.PI / 180;

        _middle = pose.FromLeft;
        _eye = Math.Min(C.EyeHeight, height - C.CeilingGap);
        var slope = Math.Tan(horizontal / 2);
        var (stand, turn) = (pose.Stand, pose.Turn);

        if (opening is { HalfWidth: > 0 } clear)
        {
            if (turn == 0)
            {
                stand = MiddleStand(stand, slope, clear, height);
                slope *= pose.Stand / stand;
            }
            else
            {
                (stand, slope, turn) = FitCorner(stand, Math.Sign(turn), clear, height);
            }
        }

        (_stand, _across) = (stand, slope);
        Turn = turn;
        (_sin, _cos) = (Math.Sin(turn), Math.Cos(turn));
        // The taller frame's half height (as a slope), of which the picture shows the lower part.
        var tall = _across * (1 + C.LensShift) / C.Aspect;

        _below = tall;
        _above = tall * (2 / (1 + C.LensShift) - 1);
    }

    /// <summary>Clockwise angle in radians from the wall normal after fitting the guide.</summary>
    internal double Turn { get; }

    /// <summary>Backs up until the full picture fits through the opening, preserving its framing at the far wall.</summary>
    private double MiddleStand(double stand, double slope, (double Distance, double HalfWidth) opening, double height)
    {
        var clear = Math.Min(opening.HalfWidth, Math.Min(_eye * C.Aspect / (1 + C.LensShift), (height - _eye) * C.Aspect / (1 - C.LensShift)));
        var share = Math.Min(1, C.OpeningFit * clear / (stand * slope));
        var preferred = stand * (1 + C.MiddlePullback);

        return Math.Min(preferred, opening.Distance / (1 - share));
    }

    /// <summary>Fits the entire corner image through the omitted rear wall with a narrower lens.</summary>
    private (double Stand, double Slope, double Turn) FitCorner(double stand, int handedness, (double Distance, double HalfWidth) opening, double height)
    {
        var angle = C.FittedCornerTurn * Math.PI / 180;
        var slope = Math.Tan(angle);
        var vertical = Math.Min(_eye * C.Aspect / (1 + C.LensShift), (height - _eye) * C.Aspect / (1 - C.LensShift));
        var throughOpening = (2 * opening.HalfWidth - C.Inset) / Math.Tan(2 * angle);
        var underCeiling = vertical * Math.Cos(2 * angle) / (slope * Math.Cos(angle));
        var setback = Math.Min(stand * C.CornerPullback, C.OpeningFit * Math.Min(throughOpening, underCeiling));

        return (opening.Distance + setback, slope, handedness * angle);
    }

    /// <summary>
    /// How much of a thing the picture shows, from points on it: null when none of them (or too small a share) is in the
    /// picture, else the picture's edges that cut it (none when it is all in view).
    /// </summary>
    /// <param name="points">Points on it: across from the left wall, from the far wall, and above the floor.</param>
    /// <param name="leastShare">The least share of the points that must be in the picture; any one point by default.</param>
    /// <returns>The edges cutting it ("left", "right", "bottom", "top"), or null when it is out of view.</returns>
    public IReadOnlyList<string>? Sees(IEnumerable<(double FromLeft, double FromFar, double Height)> points, double leastShare = 0)
    {
        ArgumentNullException.ThrowIfNull(points);
        string[] names = [P.LeftEdge, P.RightEdge, P.BottomEdge, P.TopEdge];
        var (shown, total) = (0, 0);
        var edges = new SortedSet<int>();

        foreach (var (fromLeft, fromFar, height) in points)
        {
            total++;
            // To the right of the camera and ahead of it, before turning; then ahead and sideways as it looks.
            var (right, ahead) = (fromLeft - _middle, _stand - fromFar);
            var distance = right * _sin + ahead * _cos;

            if (distance <= 0)
            {
                edges.Add(2);
                continue;
            }

            var sideways = (right * _cos - ahead * _sin) / distance;
            var up = (height - _eye) / distance;
            var outside = false;

            if (sideways < -_across)
            {
                edges.Add(0);
                outside = true;
            }

            if (sideways > _across)
            {
                edges.Add(1);
                outside = true;
            }

            if (up < -_below)
            {
                edges.Add(2);
                outside = true;
            }

            if (up > _above)
            {
                edges.Add(3);
                outside = true;
            }

            if (!outside)
            {
                shown++;
            }
        }

        return shown > 0 && shown >= total * leastShare ? edges.Select(e => names[e]).ToList() : null;
    }

    /// <summary>Evenly spread steps from one end to the other, both included.</summary>
    /// <param name="from">The first.</param>
    /// <param name="to">The last.</param>
    public static IEnumerable<double> Steps(double from, double to)
    {
        for (var i = 0; i < C.Samples; i++)
        {
            yield return from + (to - from) * i / (C.Samples - 1);
        }
    }
}
