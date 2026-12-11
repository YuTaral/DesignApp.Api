using System.Buffers.Binary;
using DesignApp.Application.Helpers;
using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Domain.Entities;
using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.Application.UseCases;

/// <summary>
/// Turns a built room into one 360-degree photo from one spot: the browser's 360-degree 3D view and each object's box in
/// it go to the image model with the room in words (<see cref="PanoramaPrompt"/>). The photo is stored with the new room,
/// whose own photo is the view straight ahead cut out of it, so every view saved later shows exactly the same room. With
/// the 360-degree view's object masks, the photo's colors are brought back to the room as planned first, as a Generate
/// run's photos are (<see cref="IPhotoColors"/>), so its walls match theirs. The room goes into the plan's design, or a
/// replaced room's place, as a Generate run's room does. Made after a run's views instead (a Realistic run's), the photo
/// goes into their room, copying every object from its first photo, and that photo stays the room's.
/// </summary>
/// <param name="plans">Where plans are stored.</param>
/// <param name="rooms">Where rooms and their photos are stored.</param>
/// <param name="currentUser">The signed-in user or guest.</param>
/// <param name="ai">The AI providers.</param>
/// <param name="imaging">Prepares the photo and cuts its first view.</param>
/// <param name="storage">Stores the photo.</param>
/// <param name="takes">Stores the first view.</param>
/// <param name="planPhotos">Checks the request, and puts the room into the plan's design or a replaced room's place.</param>
/// <param name="colors">Brings the photo's colors back to the room as planned.</param>
/// <param name="clock">When the room is made.</param>
public sealed class GeneratePlanPanorama(
    IPlanRepository plans, IRoomRepository rooms, ICurrentUser currentUser, IAiProviders ai, IPanoramaImaging imaging, IFileStorage storage, TakeStore takes,
    PlanPhotos planPhotos, IPhotoColors colors, TimeProvider clock)
{
    /// <summary>Generates the 360-degree photo and the room.</summary>
    /// <param name="planId">The plan.</param>
    /// <param name="request">The 360-degree 3D view, style, instructions, object boxes, camera spot and start direction.</param>
    /// <param name="run">The room it replaces, its look, and the run's room it goes into, copying the objects from its first photo, if any.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The room, a failure the user can read, or <c>null</c> when the user has no such plan.</returns>
    public async Task<Result<Room>?> HandleAsync(Guid planId, PanoramaRequest request, PanoramaRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.GuidePng);
        ArgumentNullException.ThrowIfNull(request.Spot);
        ArgumentNullException.ThrowIfNull(run);

        var (guidePng, style, spot, masksPng, instructions, boxes, startYaw) = request;
        var plan = await plans.FindAsync(planId, currentUser.Id, cancellationToken);

        if (plan is null)
        {
            return null;
        }

        var existing = run.RoomId is Guid roomId ? await rooms.FindAsync(roomId, currentUser.Id, cancellationToken) : null;
        // Only a new room can replace an older one.
        var replaced = await planPhotos.ReplacedAsync(plan, run.RoomId is null ? run.Replaces : null, cancellationToken);

        if (run.RoomId is not null && existing?.PlanId != plan.Id)
        {
            return Result.Failure<Room>(Constants.Messages.NotThisPlansRoom);
        }

        if (!replaced.Succeeded)
        {
            return Result.Failure<Room>(replaced.Error);
        }

        if (InputProblem(plan, request, run) is { } problem)
        {
            return Result.Failure<Room>(problem);
        }

        // In a run's room, every object copies its look from the room's first photo, as a run's later views do.
        var reference = await planPhotos.ReferenceAsync(existing, takes, cancellationToken);
        var prompt = PanoramaPrompt.Write(plan, style, instructions, run.Look, reference is not null);
        var layout = boxes?.Select(box => PlanPhotos.Layout(plan, box, reference is null ? null : run.ReferenceBoxes)).ToList();
        var size = new PhotoSize(Constants.Panoramas.Width, Constants.Panoramas.Height);
        var aiMode = run.Ai ?? plan.AiMode;
        var photo = await ai.Images(aiMode).GenerateAsync(guidePng, reference, prompt, null, layout, size, cancellationToken);

        if (!photo.Succeeded)
        {
            return Result.Failure<Room>(photo.Error);
        }

        var colored = masksPng is null ? photo.Value : colors.Correct(photo.Value, guidePng, masksPng, PhotoRegionsOf.Plan(plan));
        var picture = imaging.Prepare(colored, size.Width, size.Height);

        if (!picture.Succeeded)
        {
            return Result.Failure<Room>(picture.Error);
        }

        var now = clock.GetUtcNow();
        var id = existing?.Id ?? Guid.CreateVersion7(now);
        var key = Constants.Rooms.PanoramaKey(id);
        var front = imaging.Cut(picture.Value.Content, new PanoramaView(startYaw, Constants.Panoramas.FrontPitch, Constants.Panoramas.FrontFov),
            Constants.Panoramas.ViewWidth, Constants.Panoramas.ViewHeight);

        using (var content = new MemoryStream(picture.Value.Content, writable: false))
        {
            await storage.SaveAsync(key, content, Constants.ContentTypes.Jpeg, cancellationToken);
        }

        var stored = await takes.StoreAsync(id, front, Constants.Panoramas.ViewNote(startYaw), null, cancellationToken);

        if (!stored.Succeeded)
        {
            return Result.Failure<Room>(stored.Error);
        }

        var room = existing;

        // A new room's photo is the view straight ahead; a run's room keeps its first view's.
        if (room is null)
        {
            await takes.UseAsRoomPhotoAsync(stored.Value, cancellationToken);
            room = Room.FromPlan(id, currentUser.Id, Constants.Rooms.PhotoKey(id), stored.Value, now, aiMode, plan.Id);
            rooms.Add(room);
        }

        room.UsePanorama(new Panorama(key, picture.Value.Width, picture.Value.Height, spot, startYaw));
        rooms.AddTake(stored.Value);
        await rooms.SaveChangesAsync(cancellationToken);

        await planPhotos.PlaceAsync(plan, room, replaced.Value, cancellationToken);

        return room;
    }

    /// <summary>
    /// What is wrong with a 360-degree photo's inputs for a plan, checked before any paid work: the guide, style and
    /// instructions (<see cref="PlanPhotos.Problem"/>), the guide's proportions, the masks' size, the object boxes, the
    /// camera's spot and where its views start.
    /// </summary>
    /// <param name="plan">The plan the photo is made of.</param>
    /// <param name="request">The photo's inputs.</param>
    /// <param name="run">The run it belongs to.</param>
    /// <returns>The message for the user, or <c>null</c> when the inputs are fine.</returns>
    private static string? InputProblem(RoomPlan plan, PanoramaRequest request, PanoramaRun run)
    {
        var (guidePng, style, spot, masksPng, instructions, boxes, startYaw) = request;

        if (PlanPhotos.Problem(plan, guidePng, Constants.Panoramas.MaxGuideBytes, style, instructions) is { } problem)
        {
            return problem;
        }

        if (!IsPanoramaPng(guidePng))
        {
            return Constants.Messages.PanoramaGuide;
        }

        if (masksPng?.Length > Constants.Builder.MaxMasksBytes)
        {
            return Constants.Messages.PhotoMasks;
        }

        if (!PlanPhotos.FitAll(boxes, plan.Items.Count) || !PlanPhotos.FitAll(run.ReferenceBoxes, plan.Items.Count))
        {
            return Constants.Messages.PhotoBoxes;
        }

        if (!plan.Outline.Contains(spot.X, spot.Y))
        {
            return Constants.Messages.PanoramaSpot;
        }

        if (!double.IsFinite(startYaw) || Math.Abs(startYaw) > Rooms.MaxPanoramaStartYaw)
        {
            return Constants.Messages.PanoramaStart;
        }

        return null;
    }

    /// <summary>Whether an image is a PNG twice as wide as it is tall, from its header.</summary>
    /// <param name="image">The image.</param>
    private static bool IsPanoramaPng(byte[] image)
    {
        ReadOnlySpan<byte> signature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

        if (image.Length < 24 || !image.AsSpan(0, 8).SequenceEqual(signature))
        {
            return false;
        }

        // The first chunk is IHDR: the width, then the height, as big-endian integers.
        var width = BinaryPrimitives.ReadInt32BigEndian(image.AsSpan(16, 4));
        var height = BinaryPrimitives.ReadInt32BigEndian(image.AsSpan(20, 4));

        return height > 0 && width == height * 2 && width <= Constants.Panoramas.Width;
    }
}
