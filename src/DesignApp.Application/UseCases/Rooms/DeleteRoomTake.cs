using DesignApp.Application.Helpers;
using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace DesignApp.Application.UseCases;

/// <summary>
/// Use case: deletes one of a room's photos, with its file. When it is the room's photo, the next one (or, for the
/// last, the one before) becomes the room's photo first. A room keeps at least one photo: to remove them all, the room
/// is removed from its design. A file that can't be deleted is logged and left behind; the photo is gone either way.
/// </summary>
/// <param name="rooms">The room database.</param>
/// <param name="currentUser">Whose rooms may be changed.</param>
/// <param name="takes">Copies the next photo when the room's own is deleted.</param>
/// <param name="storage">Deletes the file.</param>
/// <param name="logger">Records a file that couldn't be deleted.</param>
public sealed partial class DeleteRoomTake(IRoomRepository rooms, ICurrentUser currentUser, TakeStore takes, IFileStorage storage, ILogger<DeleteRoomTake> logger)
{
    /// <summary>Deletes the photo.</summary>
    /// <param name="roomId">The room.</param>
    /// <param name="takeId">One of its photos.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The room, a failure for its last photo, or <c>null</c> when the user has no such room or photo.</returns>
    public async Task<Result<Room>?> HandleAsync(Guid roomId, Guid takeId, CancellationToken cancellationToken)
    {
        var room = await rooms.FindAsync(roomId, currentUser.Id, cancellationToken);
        var take = room is null ? null : await rooms.FindTakeAsync(roomId, takeId, cancellationToken);

        if (take is null)
        {
            return null;
        }

        var all = await rooms.ListTakesAsync(roomId, cancellationToken);

        if (all.Count <= 1)
        {
            return Result.Failure<Room>(Constants.Messages.LastTake);
        }

        if (room!.ChosenTakeId == take.Id)
        {
            var position = all.ToList().FindIndex(t => t.Id == take.Id);
            var next = all[position + 1 < all.Count ? position + 1 : position - 1];

            await takes.UseAsRoomPhotoAsync(next, cancellationToken);
            room.ChooseTake(next);
        }

        rooms.RemoveTake(take);
        await rooms.SaveChangesAsync(cancellationToken);

        try
        {
            await storage.DeleteAsync(take.Key, cancellationToken);
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            LogFileNotDeleted(error, take.Key);
        }

        return room;
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Couldn't delete the file {Key} of a deleted photo")]
    private partial void LogFileNotDeleted(Exception error, string key);
}
