using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;

namespace DesignApp.UnitTests;

/// <summary>Records each color correction asked for, and gives the photo back as it was.</summary>
internal sealed class RecordingPhotoColors : IPhotoColors
{
    /// <summary>The 3D views and masks each correction was asked with, in order.</summary>
    public List<(byte[] Guide, byte[] Masks)> Calls { get; } = [];

    /// <inheritdoc/>
    public byte[] Correct(byte[] photo, byte[] guidePng, byte[] masksPng, PhotoRegions regions)
    {
        Calls.Add((guidePng, masksPng));

        return photo;
    }
}
