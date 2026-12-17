using DesignApp.Domain.Entities;
using static DesignApp.Domain.Constants;

namespace DesignApp.Api.Responses;

/// <summary>One photo of a public room.</summary>
/// <param name="Url">Where to load it.</param>
/// <param name="Width">Its width in pixels.</param>
/// <param name="Height">Its height in pixels.</param>
/// <param name="Note">What was asked of the AI to make it; empty for the first photo.</param>
/// <param name="Style">The style the AI was asked for; <c>null</c> when none was, or the photo is older than kept styles.</param>
/// <param name="Palette">The furniture colors the AI was asked for (upholstery, cabinetry, accents, details); <c>null</c> when none were.</param>
public sealed record GalleryPhotoResponse(string Url, int Width, int Height, string Note, PhotoStyle? Style = null, IReadOnlyList<string>? Palette = null)
{
    /// <summary>The response for one of a room's photos.</summary>
    /// <param name="take">The photo.</param>
    public static GalleryPhotoResponse From(PhotoTake take)
    {
        ArgumentNullException.ThrowIfNull(take);

        var palette = take.Palette?.Swatches.Select(color => color.Value).ToList();

        return new(Constants.Routes.GalleryTakePhotoUrl(take.RoomId, take.Id), take.Width, take.Height, take.Note, take.Style, palette);
    }
}
