using Microsoft.AspNetCore.Mvc;

namespace DesignApp.Api.Requests;

/// <summary>The form of <c>POST /api/plans/{id}/panorama</c>: a 360-degree photo of the built room.</summary>
/// <param name="Guide">The room's 360-degree 3D view (PNG).</param>
/// <param name="Masks">The optional masks file, to bring the photo's colors back to the room as planned.</param>
/// <param name="SpotX">Where the camera stands, across the plan in cm.</param>
/// <param name="SpotY">Where the camera stands, down the plan in cm.</param>
/// <param name="StartYaw">The optional direction its views start, in degrees from its middle (0 when missing).</param>
/// <param name="Style">The optional interior style.</param>
/// <param name="Instructions">The optional words of the user for the AI.</param>
/// <param name="Boxes">The optional JSON list of each object's box in the 3D view.</param>
/// <param name="Replaces">The optional older room of the plan which the new room replaces.</param>
/// <param name="Look">The optional look: <c>Exact</c> (when missing), <c>Realistic</c>, <c>Automatic</c> or <c>Render</c>.</param>
/// <param name="Palette">The optional four comma-separated furniture colors.</param>
/// <param name="RoomId">The optional room of a run's views, which the 360-degree photo goes into.</param>
/// <param name="ReferenceBoxes">With <c>RoomId</c>: each object's box in that room's first photo.</param>
/// <param name="Ai">The optional AI for this photo: <c>Fake</c> or <c>Real</c>.</param>
/// <param name="Files">
/// Every file of the form; an automatic photo's 3D views are the four named <c>faces</c>, in the order of the cube's faces
/// (see <c>Constants.Panoramas.Faces</c>).
/// </param>
internal sealed record PanoramaForm(
    IFormFile Guide,
    IFormFile? Masks,
    [FromForm] double SpotX,
    [FromForm] double SpotY,
    [FromForm] double? StartYaw,
    [FromForm] string? Style,
    [FromForm] string? Instructions,
    [FromForm] string? Boxes,
    [FromForm] Guid? Replaces,
    [FromForm] string? Look,
    [FromForm] string? Palette,
    [FromForm] Guid? RoomId,
    [FromForm] string? ReferenceBoxes,
    [FromForm] string? Ai,
    IFormFileCollection? Files) : IPhotoForm;
