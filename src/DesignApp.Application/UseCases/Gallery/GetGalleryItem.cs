using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using static DesignApp.Domain.Constants;

namespace DesignApp.Application.UseCases;

/// <summary>Opens one public design or room, and finds the file of one of its photos.</summary>
/// <param name="gallery">Reads the public entries.</param>
/// <param name="currentUser">Who is looking, to tell a signed-in user their own vote.</param>
public sealed class GetGalleryItem(IGalleryRepository gallery, ICurrentUser currentUser)
{
    /// <summary>Opens a public design.</summary>
    /// <param name="id">The design.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The design with its rooms, or <c>null</c> when it isn't public.</returns>
    public async Task<GalleryDesign?> DesignAsync(Guid id, CancellationToken cancellationToken)
    {
        var design = await gallery.FindDesignAsync(id, cancellationToken);

        if (design is null)
        {
            return null;
        }

        var votes = await gallery.VotesAsync(GalleryKind.Design, id, currentUser.IsSignedIn ? currentUser.Id : null, cancellationToken);

        return design with { Votes = votes };
    }

    /// <summary>Opens a room anyone may see.</summary>
    /// <param name="id">The room.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The room with its photos, or <c>null</c> when it isn't visible.</returns>
    public async Task<GalleryRoom?> RoomAsync(Guid id, CancellationToken cancellationToken)
    {
        var room = await gallery.FindRoomAsync(id, cancellationToken);

        if (room is null)
        {
            return null;
        }

        var votes = await gallery.VotesAsync(GalleryKind.Room, id, currentUser.IsSignedIn ? currentUser.Id : null, cancellationToken);

        return room with { Votes = votes };
    }

    /// <summary>Finds where a visible room's photo is stored.</summary>
    /// <param name="roomId">The room.</param>
    /// <param name="takeId">One of its photos, or <c>null</c> for the room's own photo.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The storage key, or <c>null</c> when the room isn't visible or has no such photo.</returns>
    public async Task<string?> PhotoKeyAsync(Guid roomId, Guid? takeId, CancellationToken cancellationToken)
    {
        var room = await gallery.FindRoomAsync(roomId, cancellationToken);

        if (room is null)
        {
            return null;
        }

        if (takeId is null)
        {
            return room.Room.PhotoKey;
        }

        return room.Takes.FirstOrDefault(t => t.Id == takeId)?.Key;
    }
}
