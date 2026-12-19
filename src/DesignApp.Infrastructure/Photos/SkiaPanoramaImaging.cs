using System.Runtime.InteropServices;
using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Domain.Objects;
using SkiaSharp;

namespace DesignApp.Infrastructure.Photos;

/// <summary>
/// SkiaSharp implementation of <see cref="IPanoramaImaging"/>. A view is cut the way a camera at the panorama's spot
/// would see it: each of its pixels is a ray from the camera, turned by the view's tilt and then its turn, and takes the
/// panorama's color where that ray points (blended from the four nearest pixels). The panorama's middle is straight
/// ahead; its left and right ends meet behind. Stitching runs the other way: each pixel of the panorama is a ray, turned
/// back into every photo's own camera to find where that photo sees it.
/// </summary>
internal sealed class SkiaPanoramaImaging : IPanoramaImaging
{
    /// <inheritdoc/>
    public Result<PanoramaPicture> Prepare(byte[] image, int width, int height, bool hosted = false)
    {
        using var decoded = Read(image);

        if (decoded is null || decoded.Width < 2 || decoded.Height < 1)
        {
            return Result.Failure<PanoramaPicture>(Application.Constants.Messages.PanoramaPicture);
        }

        using var sized = decoded.Width == width && decoded.Height == height
            ? decoded.Copy()
            : decoded.Resize(new SKImageInfo(width, height), new SKSamplingOptions(SKCubicResampler.Mitchell));

        if (hosted)
        {
            PanoramaExposure.Adjust(sized);
        }

        return new PanoramaPicture(Encode(sized, hosted), width, height);
    }

    /// <inheritdoc/>
    public Result<PanoramaPicture> PrepareSphere(byte[] image, byte[]? masks, PanoramaSettings settings, IReadOnlyList<PlanItem> items)
    {
        using var decoded = Read(image);
        var native = settings.NativeSize();
        const int width = Application.Constants.Panoramas.Width;
        const int height = Application.Constants.Panoramas.Height;

        if (decoded is null || decoded.Width != native.Width || decoded.Height != native.Height)
        {
            return Result.Failure<PanoramaPicture>(Application.Constants.Messages.PanoramaPicture);
        }

        using var photo = decoded.Copy(SKColorType.Rgba8888);
        using var labels = masks is null ? null : Read(masks);

        if (labels is { Width: width, Height: height })
        {
            using var regions = labels.Copy(SKColorType.Rgba8888);

            if (settings.UseGptFlare)
            {
                var ids = items.Select((item, index) => (item, index))
                    .Where(pair => SphereEdges.Eligible(pair.item))
                    .Select(pair => pair.index + 1);

                SphereEdges.Apply(photo, regions, ids);
            }
            else
            {
                SphereAlignment.Apply(photo, regions);
            }
        }

        // Keep IDs discrete during alignment. Resample only the photo, then close the final 4K seam.
        using var enlarged = settings.UseGptFlare
            ? photo.Resize(new SKImageInfo(width, height), new SKSamplingOptions(SKCubicResampler.Mitchell))
            : null;
        var sphere = enlarged ?? photo;

        SphereClosure.Apply(sphere);

        return new PanoramaPicture(Encode(sphere, true), sphere.Width, sphere.Height);
    }

    /// <inheritdoc/>
    public byte[] Cut(byte[] panorama, PanoramaView view, int width, int height)
    {
        ArgumentNullException.ThrowIfNull(view);

        using var decoded = SKBitmap.Decode(panorama) ?? throw new InvalidDataException("The 360-degree photo can't be read.");
        using var source = decoded.ColorType == SKColorType.Rgba8888 ? decoded.Copy() : decoded.Copy(SKColorType.Rgba8888);
        using var result = new SKBitmap(new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Premul));
        var (sourceWidth, sourceHeight) = (source.Width, source.Height);
        var from = source.GetPixelSpan();
        var to = result.GetPixelSpan();
        var focal = height / 2.0 / Math.Tan(view.Fov * Math.PI / 360);
        var (pitch, yaw) = (view.Pitch * Math.PI / 180, view.Yaw * Math.PI / 180);
        var (cosPitch, sinPitch, cosYaw, sinYaw) = (Math.Cos(pitch), Math.Sin(pitch), Math.Cos(yaw), Math.Sin(yaw));

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                // The ray through this pixel, right, up and forward, tilted, then turned.
                var (dx, dy, dz) = (x - width / 2.0 + 0.5, -(y - height / 2.0 + 0.5), focal);
                var length = Math.Sqrt(dx * dx + dy * dy + dz * dz);
                var (rx, ry, rz) = (dx / length, dy / length, dz / length);
                var (up, ahead) = (ry * cosPitch + rz * sinPitch, -ry * sinPitch + rz * cosPitch);
                var (across, forward) = (rx * cosYaw + ahead * sinYaw, -rx * sinYaw + ahead * cosYaw);
                var u = (Math.Atan2(across, forward) + Math.PI) / (2 * Math.PI) * sourceWidth - 0.5;
                var v = (Math.PI / 2 - Math.Asin(Math.Clamp(up, -1, 1))) / Math.PI * sourceHeight - 0.5;

                Blend(from, sourceWidth, sourceHeight, u, v, to.Slice((y * width + x) * 4, 4));
            }
        }

        return Encode(result);
    }

    /// <inheritdoc/>
    public bool MatchesProjection(byte[] photo, byte[] guide)
    {
        return PanoramaProjection.Matches(photo, guide);
    }

    /// <inheritdoc/>
    public Result<byte[]> Stitch(IReadOnlyList<PanoramaFace> faces, int width, int height, byte[]? background = null)
    {
        ArgumentNullException.ThrowIfNull(faces);

        var cameras = new List<(FaceCamera Lens, byte[]? Mask)>();

        foreach (var face in faces)
        {
            using var decoded = Read(face.Image);

            if (decoded is null || decoded.Width < 2 || decoded.Height < 2)
            {
                return Result.Failure<byte[]>(Application.Constants.Messages.PanoramaPicture);
            }

            using var pixels = decoded.ColorType == SKColorType.Rgba8888 ? decoded.Copy() : decoded.Copy(SKColorType.Rgba8888);

            byte[]? detail = null;
            if (face.DetailMask is not null)
            {
                detail = FurnitureMask.Read(face.DetailMask, pixels.Width, pixels.Height);
                if (detail is null || background is null)
                {
                    return Result.Failure<byte[]>(Application.Constants.Messages.PanoramaPicture);
                }
            }

            cameras.Add((FaceCamera.Of(face.View, pixels.Bytes, pixels.Width, pixels.Height), detail));
        }

        using var fallback = background is null ? null : Read(background);

        if (background is not null && (fallback is null || fallback.Width != fallback.Height * 2))
        {
            return Result.Failure<byte[]>(Application.Constants.Messages.PanoramaPicture);
        }

        using var fallbackRgba = fallback is null ? null : fallback.Width == width && fallback.Height == height
            ? fallback.Copy(SKColorType.Rgba8888)
            : fallback.Resize(new SKImageInfo(width, height, SKColorType.Rgba8888), new SKSamplingOptions(SKFilterMode.Linear));
        var colors = fallbackRgba?.Bytes ?? new byte[width * height * 4];

        Parallel.For(0, height, y =>
        {
            Span<byte> sample = stackalloc byte[4];
            Span<double> sum = stackalloc double[4];
            var lat = Math.PI / 2 - (y + 0.5) / height * Math.PI;
            var (cosLat, up) = (Math.Cos(lat), Math.Sin(lat));

            for (var x = 0; x < width; x++)
            {
                var lon = (x + 0.5) / width * 2 * Math.PI - Math.PI;
                var (across, forward) = (Math.Sin(lon) * cosLat, Math.Cos(lon) * cosLat);
                var total = 0.0;

                sum.Clear();

                foreach (var (camera, detail) in cameras)
                {
                    if (camera.Sees(across, up, forward) is not { } seen)
                    {
                        continue;
                    }

                    Blend(camera.Pixels, camera.Width, camera.Height, seen.U, seen.V, sample);

                    var opacity = seen.Weight;
                    if (detail is not null)
                    {
                        opacity *= FurnitureMask.Weight(detail, camera.Width, seen.U, seen.V,
                            colors.AsSpan((y * width + x) * 4, 3), sample);
                    }

                    for (var c = 0; c < 4; c++)
                    {
                        sum[c] += sample[c] * opacity;
                    }

                    total += opacity;
                }

                if (total <= 0)
                {
                    continue;
                }

                var weight = background is null ? 1 : Math.Min(1, total);
                var index = (y * width + x) * 4;

                for (var c = 0; c < 4; c++)
                {
                    colors[index + c] = (byte)Math.Clamp(Math.Round(sum[c] / total * weight + colors[index + c] * (1 - weight)), 0, 255);
                }
            }
        });

        using var result = new SKBitmap(new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Premul));

        if (background is null)
        {
            PanoramaGaps.Fill(colors, width, height);
        }

        Marshal.Copy(colors, 0, result.GetPixels(), colors.Length);

        return Encode(result, cameras.Any(camera => camera.Mask is not null));
    }

    /// <summary>The panorama's color at a point between pixels: the four around it, weighted by nearness; across its ends.</summary>
    /// <param name="from">The panorama's pixels, four bytes each.</param>
    /// <param name="width">Its width.</param>
    /// <param name="height">Its height.</param>
    /// <param name="u">Across, in pixels.</param>
    /// <param name="v">Down, in pixels.</param>
    /// <param name="to">The four bytes to fill.</param>
    internal static void Blend(ReadOnlySpan<byte> from, int width, int height, double u, double v, Span<byte> to)
    {
        var (left, top) = ((int)Math.Floor(u), Math.Clamp((int)Math.Floor(v), 0, height - 2));
        var (across, down) = (u - left, Math.Clamp(v - top, 0, 1));
        var (x0, x1) = (Mod(left, width), Mod(left + 1, width));

        for (var c = 0; c < 4; c++)
        {
            var upper = from[(top * width + x0) * 4 + c] * (1 - across) + from[(top * width + x1) * 4 + c] * across;
            var lower = from[((top + 1) * width + x0) * 4 + c] * (1 - across) + from[((top + 1) * width + x1) * 4 + c] * across;

            to[c] = (byte)Math.Clamp(Math.Round(upper * (1 - down) + lower * down), 0, 255);
        }
    }

    /// <summary>An image's pixels, or <c>null</c> when it isn't an image (decoding it outright throws then).</summary>
    /// <param name="image">The image's file.</param>
    private static SKBitmap? Read(byte[] image)
    {
        using var data = SKData.CreateCopy(image);
        using var codec = SKCodec.Create(data);

        return codec is null ? null : SKBitmap.Decode(codec);
    }

    /// <summary>A remainder that is never negative, to go round the panorama's ends.</summary>
    /// <param name="value">The value.</param>
    /// <param name="size">The size to go round.</param>
    private static int Mod(int value, int size)
    {
        return ((value % size) + size) % size;
    }

    /// <summary>A bitmap as a JPEG at the stored photos' quality.</summary>
    /// <param name="bitmap">The bitmap.</param>
    /// <param name="hosted">Keep fine grain across the intermediate and final GPU images.</param>
    private static byte[] Encode(SKBitmap bitmap, bool hosted = false)
    {
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Jpeg, hosted ? 97 : Application.Constants.Photos.JpegQuality);

        return data.ToArray();
    }
}
