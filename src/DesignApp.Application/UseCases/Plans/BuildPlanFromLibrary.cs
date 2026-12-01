using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Domain.Entities;
using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.Application.UseCases;

/// <summary>
/// Builds a plan from a layout of a built-in library room: the layout's photo is copied into a room of the current user
/// (tagged with the layout, and like an upload deleted unless its photos go into a design), then read into a plan by
/// <see cref="BuildPlanFromRoom"/>.
/// </summary>
/// <param name="library">The library.</param>
/// <param name="storage">Where the copied photo is kept.</param>
/// <param name="rooms">Saves the copy.</param>
/// <param name="currentUser">Who will own the copy.</param>
/// <param name="clock">The current time.</param>
/// <param name="build">Reads the copy into a plan.</param>
public sealed class BuildPlanFromLibrary(
    ILibrary library, IFileStorage storage, IRoomRepository rooms, ICurrentUser currentUser, TimeProvider clock, BuildPlanFromRoom build)
{
    /// <summary>Copies the layout's photo and builds the plan.</summary>
    /// <param name="designId">The library design's id.</param>
    /// <param name="roomId">The room's id inside it.</param>
    /// <param name="layoutId">The layout's id inside the room.</param>
    /// <param name="aiMode">The AI that reads the photo and the plan's later steps use (the caller checks that it's allowed).</param>
    /// <param name="targetDesignId">The user's design the plan's photos go into; none when missing.</param>
    /// <param name="newDesign">Without a design: the new design its photos go into, made with the first one.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The plan and what was left out; a failure the user can read when the AI couldn't read the photo; <c>null</c> when the library has no such layout.</returns>
    public async Task<Result<PhotoPlanOutcome>?> HandleAsync(string designId, string roomId, string layoutId, AiMode aiMode, Guid? targetDesignId,
        DesignDetails? newDesign, CancellationToken cancellationToken)
    {
        var design = library.FindDesign(designId);
        var source = design?.FindRoom(roomId);
        var layout = source?.FindLayout(layoutId);

        if (design is null || source is null || layout is null)
        {
            return null;
        }

        var now = clock.GetUtcNow();
        var id = Guid.CreateVersion7(now);
        var photoKey = Constants.Rooms.PhotoKey(id);
        var room = Room.FromLibrary(id, currentUser.Id, photoKey, layout.Width, layout.Height, now, Constants.Library.RoomName(design.Id, source.Id, layout.Id), aiMode);

        await using (var photo = library.OpenPhoto(design.Id, source.Id, layout.Id))
        {
            await storage.SaveAsync(photoKey, photo, Constants.ContentTypes.Jpeg, cancellationToken);
        }

        try
        {
            rooms.Add(room);
            await rooms.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            await storage.DeleteAsync(photoKey, CancellationToken.None);

            throw;
        }

        var outcome = await build.HandleAsync(room.Id, targetDesignId, newDesign, cancellationToken);

        return outcome;
    }
}
