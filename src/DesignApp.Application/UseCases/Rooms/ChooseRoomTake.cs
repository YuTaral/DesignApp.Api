using DesignApp.Application.Helpers;
using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Domain.Entities;

namespace DesignApp.Application.UseCases;

/// <summary>Use case: one of a room's photos becomes the room's photo (its cover in designs and lists).</summary>
/// <param name="rooms">The room database.</param>
/// <param name="currentUser">Whose rooms may be changed.</param>
/// <param name="takes">Copies the photo.</param>
public sealed class ChooseRoomTake(IRoomRepository rooms, ICurrentUser currentUser, TakeStore takes)
{
    /// <summary>Makes the photo the room's.</summary>
    /// <param name="roomId">The room.</param>
    /// <param name="takeId">One of its photos.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The room, or <c>null</c> when the user has no such room or photo.</returns>
    public async Task<Result<Room>?> HandleAsync(Guid roomId, Guid takeId, CancellationToken cancellationToken)
    {
        var room = await rooms.FindAsync(roomId, currentUser.Id, cancellationToken);
        var take = room is null ? null : await rooms.FindTakeAsync(roomId, takeId, cancellationToken);

        if (take is null)
        {
            return null;
        }

        if (room!.ChosenTakeId == take.Id)
        {
            return room;
        }

        await takes.UseAsRoomPhotoAsync(take, cancellationToken);
        room.ChooseTake(take);
        await rooms.SaveChangesAsync(cancellationToken);

        return room;
    }
}
