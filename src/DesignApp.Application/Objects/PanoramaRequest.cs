using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.Application.Objects;

/// <summary>What a 360-degree photo of a room plan is made from (see <see cref="UseCases.GeneratePlanPanorama"/>).</summary>
/// <param name="GuidePng">The room's 360-degree 3D view as the browser drew it (a PNG twice as wide as it is tall).</param>
/// <param name="Style">The interior style of the photo.</param>
/// <param name="Spot">Where the camera stands, in cm on the plan.</param>
/// <param name="MasksPng">
/// Which object or surface each pixel of the 360-degree view shows (see <see cref="Interfaces.IPhotoColors.Correct"/>), to
/// correct the photo's colors; <c>null</c> to keep them as the AI made them.
/// </param>
/// <param name="Instructions">The user's own extra instructions for the AI, if any.</param>
/// <param name="Boxes">Where each object is in the 3D view; <c>null</c> to send none.</param>
/// <param name="StartYaw">Which way its views start, in degrees from its middle: towards most of the room.</param>
/// <param name="FacePngs">
/// For an automatic photo, the room's 3D views along <see cref="Constants.Panoramas.Faces"/> (PNGs of <see cref="Constants.Panoramas.FaceWidth"/> × <see cref="Constants.Panoramas.FaceHeight"/>), each made
/// into an ordinary photo and joined into the 360-degree photo; <c>null</c> otherwise.
/// </param>
public sealed record PanoramaRequest(byte[] GuidePng, PhotoStyle Style, OutlinePoint Spot, byte[]? MasksPng = null,
    string? Instructions = null, IReadOnlyList<ItemBox>? Boxes = null, double StartYaw = 0, IReadOnlyList<byte[]>? FacePngs = null);
