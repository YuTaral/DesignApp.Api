using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using Microsoft.Extensions.Logging;
using Polly.Timeout;

using Defaults = DesignApp.Infrastructure.Constants.Ai.Defaults;
using IM = DesignApp.Infrastructure.Constants.Ai.Images;
using J = DesignApp.Infrastructure.Constants.Ai.Images.Json;

namespace DesignApp.Infrastructure.Ai.Fal;

/// <summary>
/// Queues a room photo or edit on fal.ai and follows the original job until the photo is ready. The current guide goes
/// first, followed by any appearance reference. GPT Flare makes every kind of photo by default; a FLUX endpoint in the
/// settings also takes a seed and explicit object layout boxes.
/// </summary>
/// <param name="http">The fal.ai client (key, timeout per call, no retries).</param>
/// <param name="settingsStore">The AI settings, read per photo.</param>
/// <param name="logger">Records how long each photo took, and failures.</param>
internal sealed partial class FalImageGenerator(HttpClient http, IAiSettingsStore settingsStore, ILogger<FalImageGenerator> logger) : IImageGenerator
{
    /// <inheritdoc/>
    public async Task<Result<byte[]>> GenerateAsync(
        byte[] image, byte[]? reference, string prompt, int? seed, IReadOnlyList<LayoutBox>? boxes, PhotoSize? size, CancellationToken cancellationToken)
    {
        var settings = await settingsStore.GetAsync(cancellationToken);
        var images = reference is null ? [DataUri(image)] : new[] { DataUri(image), DataUri(reference) };
        var endpoint = new Uri(size?.AutomaticPanorama switch
        {
            { UseGptFlare: true } => Defaults.GptFlareImageEndpoint,
            { UseGptFlare: false } => Defaults.PanoramaEndpoint,
            null => settings.ImageEndpoint,
        });
        var gpt = endpoint.Equals(new Uri(Defaults.GptFlareImageEndpoint));
        var asked = new ImageSize(size?.Width ?? IM.Width, size?.Height ?? IM.Height);
        var pixels = gpt ? ForGpt(asked) : asked;

        object request = gpt
            ? new GptImageRequest(boxes is null ? prompt : $"{IM.GptGuidePriority} {prompt}", images, pixels, IM.OutputFormat, IM.GptQuality)
            : new FluxImageRequest(prompt, images, pixels, IM.OutputFormat, IM.PromptExpansion, seed,
                boxes?.Select(b => ToEditBox(b, reference is not null)).ToList());
        var started = Stopwatch.GetTimestamp();

        try
        {
            using var submitted = await http.PostAsJsonAsync(endpoint, request, cancellationToken);

            await submitted.EnsureAnsweredAsync(cancellationToken);
            var ticket = await submitted.Content.ReadFromJsonAsync<QueueTicket>(cancellationToken);

            if (ticket is not { StatusUrl.Length: > 0, ResponseUrl.Length: > 0 })
            {
                return Failed("the queue gave no status or result address");
            }

            var status = await WaitAsync(ticket.StatusUrl, started, cancellationToken);

            if (status != IM.Completed)
            {
                return Failed(status);
            }

            using var result = await http.GetAsync(new Uri(ticket.ResponseUrl), cancellationToken);

            await result.EnsureAnsweredAsync(cancellationToken);
            var answer = await result.Content.ReadFromJsonAsync<ImageResponse>(cancellationToken);

            if (answer?.Images is not [{ Url: { Length: > 0 } url }, ..])
            {
                return Failed("no image in the result");
            }

            var photo = await http.ReadFileAsync(url, cancellationToken);
            var seconds = Stopwatch.GetElapsedTime(started).TotalSeconds;

            LogGenerated(endpoint.AbsoluteUri, seconds);

            return photo;
        }
        catch (Exception e) when (FalCalls.IsCallFailure(e, cancellationToken))
        {
            return Failed(e.Message);
        }
    }

    /// <summary>
    /// The nearest size GPT Flare draws: the same proportions, scaled into its pixel and edge limits, on its grid.
    /// </summary>
    /// <param name="size">The size asked for.</param>
    private static ImageSize ForGpt(ImageSize size)
    {
        double area = (double)size.Width * size.Height;
        var scale = Math.Sqrt(Math.Clamp(area, IM.GptMinPixels, IM.GptMaxPixels) / area);
        var round = scale > 1 ? (Func<double, double>)Math.Ceiling : Math.Floor;

        scale = Math.Min(scale, (double)IM.GptMaxEdge / Math.Max(size.Width, size.Height));

        return new ImageSize((int)round(size.Width * scale / IM.GptGrid) * IM.GptGrid, (int)round(size.Height * scale / IM.GptGrid) * IM.GptGrid);
    }

    /// <summary>
    /// A box as the model takes it: a new object drawn in its box, or, with a reference photo that shows it, the object
    /// copied from its box there into its box here.
    /// </summary>
    /// <param name="box">The object's box.</param>
    /// <param name="referenced">Whether a reference photo is sent.</param>
    private static EditBox ToEditBox(LayoutBox box, bool referenced)
    {
        var here = new Box(box.Left, box.Top, box.Right, box.Bottom);
        var description = FalCalls.FitDescription(box.Description);

        if (!referenced || box.FromReference is not { } from)
        {
            return new EditBox(box.Label, description, here, null, null, null);
        }

        return new EditBox(box.Label, description, null, IM.ReferenceIndex, new Box(from.Left, from.Top, from.Right, from.Bottom), here);
    }

    /// <summary>An image inline, as a data URI of its own type: the 3D view is a PNG, a photo to decorate a JPEG.</summary>
    /// <param name="image">The image.</param>
    private static string DataUri(byte[] image)
    {
        var jpeg = image is [0xFF, 0xD8, ..];

        return (jpeg ? IM.JpegDataUri : IM.PngDataUri) + Convert.ToBase64String(image);
    }

    /// <summary>Follows the queued job until it is done or given up.</summary>
    /// <param name="statusUrl">Where its status is.</param>
    /// <param name="started">When it was submitted.</param>
    /// <param name="cancellationToken">Cancels the wait.</param>
    /// <returns><see cref="IM.Completed"/>, or why it failed.</returns>
    private async Task<string> WaitAsync(string statusUrl, long started, CancellationToken cancellationToken)
    {
        var errors = 0;

        while (Stopwatch.GetElapsedTime(started) < IM.MaxWait)
        {
            await Task.Delay(IM.PollInterval, cancellationToken);

            try
            {
                var status = await http.GetFromJsonAsync<QueueStatus>(new Uri(statusUrl), cancellationToken);

                errors = 0;

                if (status?.Status != IM.Completed)
                {
                    continue;
                }

                return status.Error is { Length: > 0 } error ? error : IM.Completed;
            }
            catch (Exception e) when (e is HttpRequestException or JsonException or TimeoutRejectedException)
            {
                // A status check is free, so a failed one is simply tried again.
                if (++errors >= IM.MaxStatusErrors)
                {
                    return e.Message;
                }
            }
        }

        return $"not done after {IM.MaxWait.TotalMinutes:0} minutes";
    }

    /// <summary>Logs why a photo failed and gives the user's message.</summary>
    /// <param name="reason">The reason, for the log.</param>
    private Result<byte[]> Failed(string reason)
    {
        LogFailed(reason);

        return Result.Failure<byte[]>(IM.Messages.Failed);
    }

    /// <summary>The job sent to the queue.</summary>
    /// <param name="Prompt">The instruction.</param>
    /// <param name="ImageUrls">The image to start from (the 3D view, or the photo to decorate), then any reference photo, inline.</param>
    /// <param name="ImageSize">The photo's size.</param>
    /// <param name="OutputFormat">The photo's format.</param>
    /// <param name="PromptExpansion">Whether the model may rewrite the prompt first.</param>
    /// <param name="Seed">Makes the photo repeatable; left out (a random photo) when null.</param>
    /// <param name="BoundingBoxes">Objects to draw inside given boxes; left out when null.</param>
    private sealed record FluxImageRequest(
        [property: JsonPropertyName(J.Prompt)] string Prompt,
        [property: JsonPropertyName(J.ImageUrls)] IReadOnlyList<string> ImageUrls,
        [property: JsonPropertyName(J.ImageSize)] ImageSize ImageSize,
        [property: JsonPropertyName(J.OutputFormat)] string OutputFormat,
        [property: JsonPropertyName(J.PromptExpansion)] bool PromptExpansion,
        [property: JsonPropertyName(J.Seed), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? Seed,
        [property: JsonPropertyName(J.BoundingBoxes), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<EditBox>? BoundingBoxes);

    /// <summary>GPT Flare's edit schema accepts a quality tier and ordered image references.</summary>
    private sealed record GptImageRequest(
        [property: JsonPropertyName(J.Prompt)] string Prompt,
        [property: JsonPropertyName(J.ImageUrls)] IReadOnlyList<string> ImageUrls,
        [property: JsonPropertyName(J.ImageSize)] ImageSize ImageSize,
        [property: JsonPropertyName(J.OutputFormat)] string OutputFormat,
        [property: JsonPropertyName(J.Quality)] string Quality);

    /// <summary>An object the model draws inside a box of the photo, or copies there from a reference image.</summary>
    /// <param name="Label">Its id.</param>
    /// <param name="Description">What it is and how it looks.</param>
    /// <param name="Box">Where a new object goes; left out for a copied one.</param>
    /// <param name="SourceImageIndex">The reference image a copied object is in; left out for a new one.</param>
    /// <param name="SourceBox">Where a copied object is in its reference image; left out for a new one.</param>
    /// <param name="TargetBox">Where a copied object goes; left out for a new one.</param>
    private sealed record EditBox(
        [property: JsonPropertyName(J.Label)] string Label,
        [property: JsonPropertyName(J.Description)] string Description,
        [property: JsonPropertyName(J.Box), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] Box? Box,
        [property: JsonPropertyName(J.SourceImageIndex), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? SourceImageIndex,
        [property: JsonPropertyName(J.SourceBox), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] Box? SourceBox,
        [property: JsonPropertyName(J.TargetBox), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] Box? TargetBox);

    /// <summary>A box as shares of the photo, 0 at the left and top.</summary>
    /// <param name="XMin">Its left edge.</param>
    /// <param name="YMin">Its top edge.</param>
    /// <param name="XMax">Its right edge.</param>
    /// <param name="YMax">Its bottom edge.</param>
    private sealed record Box(
        [property: JsonPropertyName(J.XMin)] double XMin,
        [property: JsonPropertyName(J.YMin)] double YMin,
        [property: JsonPropertyName(J.XMax)] double XMax,
        [property: JsonPropertyName(J.YMax)] double YMax);

    /// <summary>A photo's size in pixels.</summary>
    /// <param name="Width">Its width.</param>
    /// <param name="Height">Its height.</param>
    private sealed record ImageSize(
        [property: JsonPropertyName(J.Width)] int Width,
        [property: JsonPropertyName(J.Height)] int Height);

    /// <summary>Where the queued job can be followed.</summary>
    /// <param name="StatusUrl">Its status.</param>
    /// <param name="ResponseUrl">Its result.</param>
    private sealed record QueueTicket(
        [property: JsonPropertyName(J.StatusUrl)] string? StatusUrl,
        [property: JsonPropertyName(J.ResponseUrl)] string? ResponseUrl);

    /// <summary>The job's status.</summary>
    /// <param name="Status">Queued, in progress or completed.</param>
    /// <param name="Error">Why it failed, if it did.</param>
    private sealed record QueueStatus(
        [property: JsonPropertyName(J.Status)] string? Status,
        [property: JsonPropertyName(J.Error)] string? Error);

    /// <summary>The job's result.</summary>
    /// <param name="Images">The photos.</param>
    private sealed record ImageResponse([property: JsonPropertyName(J.Images)] List<ResultImage>? Images);

    /// <summary>One photo of the result.</summary>
    /// <param name="Url">Where it is, or the photo inline.</param>
    private sealed record ResultImage([property: JsonPropertyName(J.Url)] string? Url);

    [LoggerMessage(Level = LogLevel.Information, Message = "fal.ai ({Endpoint}) made a photo of a built room in {Seconds:0.0} s")]
    private partial void LogGenerated(string endpoint, double seconds);

    [LoggerMessage(Level = LogLevel.Warning, Message = "fal.ai couldn't make a photo of a built room: {Reason}")]
    private partial void LogFailed(string reason);
}
