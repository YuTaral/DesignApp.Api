using DesignApp.Application.Helpers;
using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Domain.Entities;
using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.Application.UseCases;

/// <summary>
/// Use case: the image model redesigns a photo of a real room (style, color palette, chosen parts, the user's words).
/// The result is added to the room's photos; with the first one, the photo as uploaded becomes the first of them, to
/// compare with and go back to. With the real AI it costs money.
/// </summary>
/// <param name="rooms">The room database.</param>
/// <param name="currentUser">Whose rooms may be redesigned.</param>
/// <param name="ai">The AI providers.</param>
/// <param name="storage">Where the uploaded photo is.</param>
/// <param name="takes">Stores the new photos.</param>
public sealed class RedesignRoom(IRoomRepository rooms, ICurrentUser currentUser, IAiProviders ai, IFileStorage storage, TakeStore takes)
{
    /// <summary>Makes the redesigned photo.</summary>
    /// <param name="roomId">The room.</param>
    /// <param name="takeId">The photo to start from; <c>null</c> for the photo as uploaded.</param>
    /// <param name="roomType">What kind of room it is.</param>
    /// <param name="areas">The only parts that may change; none for no limit.</param>
    /// <param name="style">The interior style, if any.</param>
    /// <param name="palette">Four comma-separated colors, if any.</param>
    /// <param name="instructions">The user's own words, if any.</param>
    /// <param name="note">How the new photo is described in the room's photos.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The new photo, a failure the user can read, or <c>null</c> when the user has no such room or photo.</returns>
    public async Task<Result<PhotoTake>?> HandleAsync(Guid roomId, Guid? takeId, RoomType? roomType, IReadOnlyList<RedesignArea>? areas,
        PhotoStyle? style, string? palette, string? instructions, string? note, CancellationToken cancellationToken)
    {
        var room = await rooms.FindAsync(roomId, currentUser.Id, cancellationToken);
        var words = instructions?.Trim() ?? "";
        var parts = areas?.Distinct().ToList() ?? [];

        if (room is null)
        {
            return null;
        }

        if (roomType is not { } type || !Enum.IsDefined(type) || parts.Any(a => !Enum.IsDefined(a)) || (style is { } s && !Enum.IsDefined(s)))
        {
            return Result.Failure<PhotoTake>(Constants.Messages.RedesignChoices);
        }

        if (!PhotoPalette.TryRead(palette, out var colors))
        {
            return Result.Failure<PhotoTake>(Constants.Messages.InvalidPhotoPalette);
        }

        if (words.Length > Constants.Builder.MaxInstructionsLength)
        {
            return Result.Failure<PhotoTake>(Constants.Messages.PhotoInstructions);
        }

        if (parts.Count == 0 && style is null or PhotoStyle.AsBuilt && colors is null && words.Length == 0)
        {
            return Result.Failure<PhotoTake>(Constants.Messages.RedesignNothing);
        }

        var all = await rooms.ListTakesAsync(room.Id, cancellationToken);
        var source = takeId is null ? (all.Count > 0 ? all[0] : null) : all.FirstOrDefault(t => t.Id == takeId);

        if (takeId is not null && source is null)
        {
            return null;
        }

        var picture = source is null
            ? await storage.ReadAllBytesAsync(room.PhotoKey, cancellationToken)
            : await takes.ReadAsync(source, cancellationToken);
        var (width, height) = source is null ? (room.Width, room.Height) : (source.Width, source.Height);
        var prompt = Constants.Builder.Prompt.Redesign(new RedesignChoices(type, parts, style, colors, words));
        var made = await ai.Images(room.AiMode).GenerateAsync(picture, null, prompt, null, null, SizeFor(width, height), cancellationToken);

        if (!made.Succeeded)
        {
            return Result.Failure<PhotoTake>(made.Error);
        }

        if (source is null)
        {
            var original = await takes.StoreAsync(room.Id, picture, "", null, cancellationToken);

            if (!original.Succeeded)
            {
                return original;
            }

            source = original.Value;
            rooms.AddTake(source);
            room.ChooseTake(source);
        }

        var described = note?.Trim() ?? "";
        var stored = await takes.StoreAsync(room.Id, made.Value,
            described[..Math.Min(described.Length, DesignApp.Domain.Constants.Rooms.MaxTakeNoteLength)], source.Id, cancellationToken,
            style is null or PhotoStyle.AsBuilt ? source.Style : style, colors ?? source.Palette);

        if (!stored.Succeeded)
        {
            return stored;
        }

        rooms.AddTake(stored.Value);
        await rooms.SaveChangesAsync(cancellationToken);

        return stored;
    }

    /// <summary>The size the model makes: the photo's own shape, its long side capped, both sides on the model's grid.</summary>
    /// <param name="width">The photo's width.</param>
    /// <param name="height">The photo's height.</param>
    private static PhotoSize SizeFor(int width, int height)
    {
        var scale = Math.Min(1d, (double)Constants.Redesign.LongSide / Math.Max(width, height));

        return new PhotoSize(OnGrid(width * scale), OnGrid(height * scale));
    }

    /// <summary>A side rounded to the model's grid.</summary>
    /// <param name="side">The side in pixels.</param>
    private static int OnGrid(double side)
    {
        return Math.Max(Constants.Redesign.MinSide, (int)Math.Round(side / Constants.Redesign.Grid) * Constants.Redesign.Grid);
    }
}
