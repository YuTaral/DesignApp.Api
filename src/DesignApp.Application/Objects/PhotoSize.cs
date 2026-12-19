namespace DesignApp.Application.Objects;

/// <summary>The size of a picture the image model makes, in pixels.</summary>
/// <param name="Width">Its width.</param>
/// <param name="Height">Its height.</param>
public sealed record PhotoSize(int Width, int Height)
{
    /// <summary>Use the dedicated equirectangular edit model independently of the still-photo settings.</summary>
    public PanoramaSettings? AutomaticPanorama { get; init; }
}
