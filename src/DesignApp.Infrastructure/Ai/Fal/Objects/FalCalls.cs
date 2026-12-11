using System.Text.Json;
using Polly.Timeout;

namespace DesignApp.Infrastructure.Ai.Fal;

/// <summary>What every call to fal.ai shares: reading the file an answer points at, and which errors mean a failed call.</summary>
internal static class FalCalls
{
    /// <summary>The file an answer points at: inline, as a data URI, or at an address to download.</summary>
    /// <param name="http">The fal.ai client.</param>
    /// <param name="url">The data URI or address.</param>
    /// <param name="cancellationToken">Cancels the download.</param>
    /// <returns>The file's bytes.</returns>
    public static async Task<byte[]> ReadFileAsync(this HttpClient http, string url, CancellationToken cancellationToken)
    {
        if (url.StartsWith(Constants.Ai.Fal.DataUriScheme, StringComparison.Ordinal))
        {
            return Convert.FromBase64String(url[(url.IndexOf(',', StringComparison.Ordinal) + 1)..]);
        }

        return await http.GetByteArrayAsync(new Uri(url), cancellationToken);
    }

    /// <summary>
    /// A description cut to what fal.ai takes: at the last separator (a comma or semicolon) that fits, so no module or
    /// detail is cut in half. The whole description is also in the prompt.
    /// </summary>
    /// <param name="description">The object's description.</param>
    /// <returns>The description, shortened when it is too long.</returns>
    public static string FitDescription(string description)
    {
        ArgumentNullException.ThrowIfNull(description);

        var max = Constants.Ai.Fal.MaxDescriptionLength;

        if (description.Length <= max)
        {
            return description;
        }

        var cut = description.LastIndexOfAny([',', ';'], max - 1);

        return cut > 0 ? description[..cut] : description[..max];
    }

    /// <summary>
    /// Throws for a failed answer, with the start of what the service said in it: the reason for a refused job is only
    /// there, not in the status code.
    /// </summary>
    /// <param name="answer">The answer.</param>
    /// <param name="cancellationToken">Cancels reading it.</param>
    public static async Task EnsureAnsweredAsync(this HttpResponseMessage answer, CancellationToken cancellationToken)
    {
        if (answer.IsSuccessStatusCode)
        {
            return;
        }

        var body = await answer.Content.ReadAsStringAsync(cancellationToken);
        var shown = body[..Math.Min(body.Length, Constants.Ai.Fal.MaxErrorLength)];

        throw new HttpRequestException($"{(int)answer.StatusCode} {answer.ReasonPhrase}: {shown}", null, answer.StatusCode);
    }

    /// <summary>
    /// Whether an error means the call failed (the service, its answer or the time it took), so the user is told,
    /// rather than a bug or the user cancelling.
    /// </summary>
    /// <param name="error">The error.</param>
    /// <param name="cancellationToken">The call's token: a cancel through it is the user's, not a failure.</param>
    public static bool IsCallFailure(Exception error, CancellationToken cancellationToken)
    {
        return error is HttpRequestException or JsonException or FormatException or TimeoutRejectedException
            || (error is TaskCanceledException && !cancellationToken.IsCancellationRequested);
    }
}
