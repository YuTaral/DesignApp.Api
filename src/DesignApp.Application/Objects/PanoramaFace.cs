namespace DesignApp.Application.Objects;

/// <summary>One ordinary photo taken from a 360-degree photo's spot, to be joined with others into it.</summary>
/// <param name="Image">The photo (JPEG or PNG).</param>
/// <param name="View">Which way it looks from the 360-degree photo's middle, and its lens across its height.</param>
public sealed record PanoramaFace(byte[] Image, PanoramaView View)
{
    /// <summary>Optional same-camera item IDs. Zero protects the Blender background.</summary>
    public byte[]? DetailMask { get; init; }
}
