using System.Text.Json;
using DesignApp.Api.Requests;
using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Domain.Entities;
using DesignApp.Domain.Objects;
using Microsoft.AspNetCore.Http.HttpResults;
using static DesignApp.Domain.Constants;

namespace DesignApp.Api.Helpers;

/// <summary>
/// Reads and checks the form fields of the photo requests (<see cref="IPhotoForm"/>), so each endpoint only adds what is
/// its own. A field that can't be read is answered with a 400 the user can read.
/// </summary>
internal static class PhotoFormReader
{
    /// <summary>How the <c>boxes</c> form fields are read (camelCase JSON).</summary>
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    /// <summary>Checks the shared fields and the size of the files.</summary>
    /// <param name="form">The form.</param>
    /// <param name="aiProviders">Says which AI may be chosen.</param>
    /// <param name="maxGuideBytes">The largest 3D view file allowed.</param>
    /// <param name="guideMessage">What to tell the user when the 3D view is too large.</param>
    /// <param name="input">What was read, when this returns <c>null</c>.</param>
    /// <returns>The 400 answer for the first field that is wrong, or <c>null</c> when all are fine.</returns>
    public static ProblemHttpResult? Read(IPhotoForm form, IAiProviders aiProviders, long maxGuideBytes, string guideMessage, out PhotoInput input)
    {
        input = new PhotoInput(null, PhotoStyle.AsBuilt, PhotoLook.Exact, null, null, null);

        if (!TryReadAi(form.Ai, aiProviders, out var aiMode, out var aiProblem))
        {
            return aiProblem;
        }

        if (!TryReadChoice(form.Style, PhotoStyle.AsBuilt, out var style))
        {
            return Fail(Application.Constants.Messages.UnknownPhotoStyle);
        }

        if (!PhotoPalette.TryRead(form.Palette, out var colors))
        {
            return Fail(Application.Constants.Messages.InvalidPhotoPalette);
        }

        if (!TryReadChoice(form.Look, PhotoLook.Exact, out var look))
        {
            return Fail(Application.Constants.Messages.UnknownPhotoLook);
        }

        if (form.Guide.Length > maxGuideBytes)
        {
            return Fail(guideMessage);
        }

        if (!TryReadBoxes(form.Boxes, out var layout) || !TryReadBoxes(form.ReferenceBoxes, out var inReference))
        {
            return Fail(Application.Constants.Messages.PhotoBoxes);
        }

        if (form.Masks?.Length > Application.Constants.Builder.MaxMasksBytes)
        {
            return Fail(Application.Constants.Messages.PhotoMasks);
        }

        input = new PhotoInput(aiMode, style, look, colors, layout, inReference);

        return null;
    }

    /// <summary>Reads an optional form field holding one of an enum's names, such as <c>style</c> or <c>look</c>.</summary>
    /// <typeparam name="T">The enum.</typeparam>
    /// <param name="field">The field; empty or missing for <paramref name="fallback"/>.</param>
    /// <param name="fallback">The value when the field is empty or missing.</param>
    /// <param name="choice">The value.</param>
    /// <returns>Whether the field was empty or a known name.</returns>
    public static bool TryReadChoice<T>(string? field, T fallback, out T choice)
        where T : struct, Enum
    {
        choice = fallback;

        return string.IsNullOrWhiteSpace(field) || (Enum.TryParse(field, ignoreCase: true, out choice) && Enum.IsDefined(choice));
    }

    /// <summary>The 400 answer of a photo request that can't be made.</summary>
    /// <param name="message">What to tell the user.</param>
    public static ProblemHttpResult Fail(string message)
    {
        return Problems.BadRequest(message, Constants.Titles.GenerateFailed);
    }

    /// <summary>An uploaded file's bytes.</summary>
    /// <param name="file">The file.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    public static async Task<byte[]> ReadAllAsync(IFormFile file, CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();

        await using (var content = file.OpenReadStream())
        {
            await content.CopyToAsync(buffer, cancellationToken);
        }

        return buffer.ToArray();
    }

    /// <summary>Reads the optional <c>ai</c> form field of a photo request: the AI chosen for it, if any.</summary>
    /// <param name="ai">The field: <c>Fake</c> or <c>Real</c>; empty or missing for the plan's own AI.</param>
    /// <param name="aiProviders">Says which AI may be chosen.</param>
    /// <param name="mode">The AI chosen, or <c>null</c> for the plan's own.</param>
    /// <param name="problem">The 400 answer for an unknown or unavailable AI, when this returns <c>false</c>.</param>
    /// <returns>Whether the field was empty or an AI that may be used.</returns>
    private static bool TryReadAi(string? ai, IAiProviders aiProviders, out AiMode? mode, out ProblemHttpResult? problem)
    {
        mode = null;
        problem = null;

        if (string.IsNullOrWhiteSpace(ai))
        {
            return true;
        }

        problem = AiModeChoice.TryResolve(ai, aiProviders.Availability, out var chosen);
        mode = chosen;

        return problem is null;
    }

    /// <summary>Reads a form field's JSON list of object boxes.</summary>
    /// <param name="json">The field; empty or missing for none.</param>
    /// <param name="boxes">The boxes, or <c>null</c> for none.</param>
    /// <returns>Whether the field was empty or a list of boxes.</returns>
    private static bool TryReadBoxes(string? json, out List<ItemBox>? boxes)
    {
        boxes = null;

        if (string.IsNullOrWhiteSpace(json))
        {
            return true;
        }

        try
        {
            var read = JsonSerializer.Deserialize<List<ItemBoxRequest>>(json, Json);

            boxes = read?.Select(b => new ItemBox(b.Item, b.Left, b.Top, b.Right, b.Bottom, b.Occluded)).ToList();

            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
