namespace DesignApp.Application.Objects;

/// <summary>One startup selection for the prompt, paid endpoint and processing of a full sphere.</summary>
/// <param name="UseGptFlare">Use Flare with selective corrections. False restores the FLUX pipeline.</param>
public sealed record PanoramaSettings(bool UseGptFlare)
{
    /// <summary>Native 2:1 edit size before resampling for the 4K viewer.</summary>
    public PhotoSize NativeSize() => UseGptFlare
        ? new PhotoSize(3840, 1920) { AutomaticPanorama = this }
        : new PhotoSize(Constants.Panoramas.Width, Constants.Panoramas.Height) { AutomaticPanorama = this };
}
