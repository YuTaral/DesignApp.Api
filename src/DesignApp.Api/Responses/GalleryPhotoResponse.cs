namespace DesignApp.Api.Responses;

/// <summary>One photo of a public room.</summary>
/// <param name="Url">Where to load it.</param>
/// <param name="Width">Its width in pixels.</param>
/// <param name="Height">Its height in pixels.</param>
/// <param name="Note">What was asked of the AI to make it; empty for the first photo.</param>
public sealed record GalleryPhotoResponse(string Url, int Width, int Height, string Note);
