using DesignApp.Application.Objects;

namespace DesignApp.Application.Interfaces;

/// <summary>Registers a front-facing kitchen photo to the visible island and wall edges in its 3D guide.</summary>
public interface IKitchenPhotoAlignment
{
    /// <summary>Returns a registered PNG, or null when the framing cannot be matched confidently.</summary>
    byte[]? Align(byte[] photo, byte[] guide, ItemBox island, CancellationToken cancellationToken);
}
