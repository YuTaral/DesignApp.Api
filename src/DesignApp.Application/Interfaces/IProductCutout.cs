namespace DesignApp.Application.Interfaces;

/// <summary>Derives a transparent appearance image from a marked photograph.</summary>
public interface IProductCutout
{
    /// <summary>Keeps the product intact when its background cannot be distinguished reliably.</summary>
    /// <param name="crop">The saved marked image.</param>
    /// <returns>A transparent PNG when confident, or null when the original should be used.</returns>
    byte[]? Create(byte[] crop);
}
