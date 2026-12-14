using DesignApp.Application.Helpers;
using DesignApp.Application.Interfaces;
using DesignApp.Domain.Entities;
using DesignApp.Domain.Exceptions;
using DesignApp.Domain.Objects;


namespace DesignApp.Application.UseCases;

/// <summary>Creates a design, empty or with one of the user's rooms as its first.</summary>
/// <param name="rooms">Finds the room, checking it is the user's.</param>
/// <param name="designs">Stores the design.</param>
/// <param name="currentUser">Who saves it.</param>
/// <param name="clock">Stamps the design.</param>
public sealed class CreateDesign(IRoomRepository rooms, IDesignRepository designs, ICurrentUser currentUser, TimeProvider clock)
{
    /// <summary>Creates the design.</summary>
    /// <param name="roomId">Its first room; none for an empty design.</param>
    /// <param name="name">What the user calls the design.</param>
    /// <param name="description">An optional short description.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The new design, or <c>null</c> when the user has no such room.</returns>
    /// <exception cref="DomainException">The room is in a design already, or the name or description is invalid.</exception>
    public async Task<Design?> HandleAsync(Guid? roomId, string name, string? description, CancellationToken cancellationToken)
    {
        if (roomId is not Guid first)
        {
            var empty = Design.CreateEmpty(currentUser.Id, name, description, clock.GetUtcNow());

            designs.Add(empty);
            await designs.SaveChangesAsync(cancellationToken);

            return empty;
        }

        var room = await rooms.FindAsync(first, currentUser.Id, cancellationToken);

        if (room is null)
        {
            return null;
        }

        if (await designs.IsRoomInADesignAsync(room.Id, cancellationToken))
        {
            throw new DomainException(Constants.Messages.RoomInADesign);
        }

        var design = Design.Create(room, currentUser.Id, name, description, clock.GetUtcNow());

        designs.Add(design);
        await designs.SaveChangesAsync(cancellationToken);

        return design;
    }
}
