using Microsoft.AspNetCore.Mvc;

namespace DesignApp.Api.Requests;

/// <summary>The form of <c>POST /api/plans/{id}/generate</c>: a photo of the built room from one view.</summary>
/// <param name="Guide">The room's 3D view (PNG).</param>
/// <param name="Masks">The optional masks file, to bring the photo's colors back to the room as planned.</param>
/// <param name="Style">The optional interior style.</param>
/// <param name="Instructions">The optional words of the user for the AI.</param>
/// <param name="Seed">The optional seed, to repeat a photo.</param>
/// <param name="Boxes">The optional JSON list of each object's box in the 3D view.</param>
/// <param name="View">The optional wall the photo looks at.</param>
/// <param name="Corner">The optional corner the photo is taken from.</param>
/// <param name="ReferenceView">With the run's later photos: the wall the run's first photo looked at.</param>
/// <param name="ReferenceCorner">With the run's later photos: the corner the run's first photo was taken from.</param>
/// <param name="RoomId">The optional room of the run's earlier photos, which this photo goes into.</param>
/// <param name="Note">The optional note: what the photo is, such as its view's name.</param>
/// <param name="Replaces">The optional older room of the plan which the new room replaces in its designs.</param>
/// <param name="ReferenceBoxes">With the run's later photos: each object's box in the run's first photo.</param>
/// <param name="Look">The optional look: <c>Exact</c> (when missing), <c>Realistic</c>, <c>Automatic</c> or <c>Render</c>.</param>
/// <param name="Palette">The optional four comma-separated furniture colors.</param>
/// <param name="ProductReferences">Whether to try cropped product references on a later Realistic view.</param>
/// <param name="Ai">The optional AI for this photo: <c>Fake</c> or <c>Real</c>.</param>
internal sealed record GenerateForm(
    IFormFile Guide,
    IFormFile? Masks,
    [FromForm] string? Style,
    [FromForm] string? Instructions,
    [FromForm] int? Seed,
    [FromForm] string? Boxes,
    [FromForm] int? View,
    [FromForm] string? Corner,
    [FromForm] int? ReferenceView,
    [FromForm] string? ReferenceCorner,
    [FromForm] Guid? RoomId,
    [FromForm] string? Note,
    [FromForm] Guid? Replaces,
    [FromForm] string? ReferenceBoxes,
    [FromForm] string? Look,
    [FromForm] string? Palette,
    [FromForm] bool? ProductReferences,
    [FromForm] string? Ai) : IPhotoForm;
