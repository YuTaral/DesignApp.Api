using static DesignApp.Domain.Constants;

namespace DesignApp.Application.Objects;

/// <summary>What a photo of a room plan is made from (see <see cref="UseCases.GeneratePlanRoom"/>).</summary>
/// <param name="GuidePng">The room's simple 3D view as the browser drew it (PNG).</param>
/// <param name="Style">The interior style of the photo.</param>
/// <param name="MasksPng">
/// Which object or surface each pixel of the 3D view shows (see <see cref="Interfaces.IPhotoColors.Correct"/>), to correct
/// the photo's colors by; <c>null</c> to keep them as the image model made them.
/// </param>
/// <param name="Instructions">The user's own extra instructions for the AI, if any.</param>
/// <param name="Seed">
/// Makes the photo repeatable (see <see cref="Interfaces.IImageGenerator.GenerateAsync"/>); <c>null</c> for a random one.
/// </param>
/// <param name="Boxes">
/// Where each object is in the 3D view, as the browser drew it; the image model must keep each one in its box.
/// <c>null</c> to send none.
/// </param>
/// <param name="Shot">
/// The view the photo is made from (the guide must be drawn from it); <c>null</c> for the room's own. The plan keeps its
/// own view either way.
/// </param>
public sealed record PlanPhotoRequest(byte[] GuidePng, PhotoStyle Style, byte[]? MasksPng = null, string? Instructions = null,
    int? Seed = null, IReadOnlyList<ItemBox>? Boxes = null, PlanShot? Shot = null);
