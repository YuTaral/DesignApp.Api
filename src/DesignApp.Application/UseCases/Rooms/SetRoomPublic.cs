using DesignApp.Application.Interfaces;
using DesignApp.Domain.Entities;

namespace DesignApp.Application.UseCases;

/// <summary>Shows a room's photos to everyone in the gallery, or takes them out again.</summary>
/// <param name="rooms">Loads and saves the room.</param>
/// <param name="currentUser">Whose rooms may be changed.</param>
/// <param name="clock">Stamps the change.</param>
public sealed class SetRoomPublic(IRoomRepository rooms, ICurrentUser currentUser, TimeProvider clock)
{
    /// <summary>Makes the room public or private.</summary>
    /// <param name="id">The room.</param>
    /// <param name="isPublic">Whether it should be public.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The room, or <c>null</c> when the user has no such room.</returns>
    public async Task<Room?> HandleAsync(Guid id, bool isPublic, CancellationToken cancellationToken)
    {
        var room = await rooms.FindAsync(id, currentUser.Id, cancellationToken);

        if (room is null)
        {
            return null;
        }

        room.SetPublic(isPublic, clock.GetUtcNow());
        await rooms.SaveChangesAsync(cancellationToken);

        return room;
    }
}
