using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using SkiaSharp;

namespace DesignApp.Infrastructure.Photos;

/// <summary>SkiaSharp implementation of <see cref="IRoomImaging"/>: scales a room photo for the AI that reads it.</summary>
internal sealed class SkiaRoomImaging : IRoomImaging
{
    /// <inheritdoc/>
    public AnalysisImage PrepareForAnalysis(Stream photo)
    {
        using var buffer = new MemoryStream();

        photo.CopyTo(buffer);
        var jpeg = buffer.ToArray();

        using var source = SKBitmap.Decode(jpeg) ?? throw new InvalidOperationException("The stored photo can't be decoded.");
        var scale = Math.Min(1f, (float)Application.Constants.Analysis.MaxLongEdge / Math.Max(source.Width, source.Height));

        if (scale >= 1f)
        {
            return new AnalysisImage(jpeg, source.Width, source.Height);
        }

        var info = new SKImageInfo(
            Math.Max(1, (int)Math.Round(source.Width * scale)),
            Math.Max(1, (int)Math.Round(source.Height * scale)),
            SKColorType.Rgba8888, SKAlphaType.Premul, SKColorSpace.CreateSrgb());
        using var scaled = source.Resize(info, new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));
        using var image = SKImage.FromBitmap(scaled);
        using var encoded = image.Encode(SKEncodedImageFormat.Jpeg, Application.Constants.Photos.JpegQuality);

        return new AnalysisImage(encoded.ToArray(), info.Width, info.Height);
    }
}
