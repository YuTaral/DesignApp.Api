using DesignApp.Application.Objects;
using DesignApp.Domain.Objects;

namespace DesignApp.Application.Interfaces;

/// <summary>Prepares 360-degree photos and cuts ordinary views out of them.</summary>
public interface IPanoramaImaging
{
    /// <summary>Align one full-sphere edit to the browser’s measured masks and close its longitude seam.</summary>
    Result<PanoramaPicture> PrepareSphere(byte[] image, byte[]? masks, PanoramaSettings settings, IReadOnlyList<PlanItem> items);

    /// <summary>Turns a picture from the image model into a stored 360-degree photo of the given size.</summary>
    /// <param name="image">The picture (JPEG or PNG), roughly twice as wide as it is tall.</param>
    /// <param name="width">The photo's width.</param>
    /// <param name="height">The photo's height (half its width).</param>
    /// <param name="hosted">Apply the hosted renderer’s interior exposure correction.</param>
    /// <returns>The photo as a JPEG, or why the picture can't be used.</returns>
    Result<PanoramaPicture> Prepare(byte[] image, int width, int height, bool hosted = false);

    /// <summary>Cuts an ordinary view out of a 360-degree photo, as a camera at its spot would see it.</summary>
    /// <param name="panorama">The 360-degree photo (JPEG).</param>
    /// <param name="view">Which way the view looks, and its lens.</param>
    /// <param name="width">The view's width in pixels.</param>
    /// <param name="height">The view's height in pixels.</param>
    /// <returns>The view as a JPEG.</returns>
    byte[] Cut(byte[] panorama, PanoramaView view, int width, int height);

    /// <summary>Checks that a generated view preserves the guide's lens, crop and structural edges.</summary>
    bool MatchesProjection(byte[] photo, byte[] guide);

    /// <summary>
    /// Joins ordinary photos taken from one spot into a 360-degree photo: each of its pixels takes the color of every
    /// photo that sees that way, blended so that the photos fade into each other where they overlap.
    /// </summary>
    /// <param name="faces">The photos and which way each looks; together they must see every way.</param>
    /// <param name="width">The 360-degree photo's width.</param>
    /// <param name="height">Its height (half its width).</param>
    /// <param name="background">A full 3D panorama to use where the photos do not cover the sphere.</param>
    /// <returns>The 360-degree photo as a JPEG, or why a photo can't be used.</returns>
    Result<byte[]> Stitch(IReadOnlyList<PanoramaFace> faces, int width, int height, byte[]? background = null);
}
