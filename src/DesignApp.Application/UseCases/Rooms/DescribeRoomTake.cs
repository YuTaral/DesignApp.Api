using DesignApp.Application.Interfaces;
using DesignApp.Domain.Entities;
using DesignApp.Domain.Exceptions;

namespace DesignApp.Application.UseCases;

/// <summary>Use case: the owner writes or changes the description of one of a room's photos.</summary>
/// <param name="rooms">The room database.</param>
/// <param name="currentUser">Whose rooms may be changed.</param>
public sealed class DescribeRoomTake(IRoomRepository rooms, ICurrentUser currentUser)
{
    /// <summary>Sets the photo's description.</summary>
    /// <param name="roomId">The room.</param>
    /// <param name="takeId">One of its photos.</param>
    /// <param name="note">The description; empty clears it.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The photo, or <c>null</c> when the user has no such room or photo.</returns>
    /// <exception cref="DomainException">The description is too long.</exception>
    public async Task<PhotoTake?> HandleAsync(Guid roomId, Guid takeId, string note, CancellationToken cancellationToken)
    {
        var room = await rooms.FindAsync(roomId, currentUser.Id, cancellationToken);
        var take = room is null ? null : await rooms.FindTakeAsync(roomId, takeId, cancellationToken);

        if (take is null)
        {
            return null;
        }

        take.Describe(note);
        await rooms.SaveChangesAsync(cancellationToken);

        return take;
    }
}
