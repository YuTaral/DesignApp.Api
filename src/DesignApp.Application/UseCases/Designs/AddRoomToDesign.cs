using DesignApp.Application.Helpers;
using DesignApp.Application.Interfaces;
using DesignApp.Domain.Entities;
using DesignApp.Domain.Exceptions;
using DesignApp.Domain.Objects;


namespace DesignApp.Application.UseCases;

/// <summary>Adds one of the user's rooms to a design (such as a photo just uploaded from the design's page).</summary>
/// <param name="rooms">Finds the room.</param>
/// <param name="designs">Loads and saves the design.</param>
/// <param name="currentUser">Whose rooms and designs these are.</param>
/// <param name="clock">Stamps the change.</param>
public sealed class AddRoomToDesign(IRoomRepository rooms, IDesignRepository designs, ICurrentUser currentUser, TimeProvider clock)
{
    /// <summary>Adds the room.</summary>
    /// <param name="designId">The design.</param>
    /// <param name="roomId">The room.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The design, or <c>null</c> when the user has no such design or room.</returns>
    /// <exception cref="DomainException">The room is in a design already, or the design is full.</exception>
    public async Task<Design?> HandleAsync(Guid designId, Guid roomId, CancellationToken cancellationToken)
    {
        var design = await designs.FindAsync(designId, currentUser.Id, cancellationToken);
        var room = await rooms.FindAsync(roomId, currentUser.Id, cancellationToken);

        if (design is null || room is null)
        {
            return null;
        }

        if (await designs.IsRoomInADesignAsync(room.Id, cancellationToken))
        {
            throw new DomainException(Constants.Messages.RoomInADesign);
        }

        design.AddRoom(room, clock.GetUtcNow());
        await designs.SaveChangesAsync(cancellationToken);

        return design;
    }
}
