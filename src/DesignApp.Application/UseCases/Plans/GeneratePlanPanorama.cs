using System.Buffers.Binary;
using DesignApp.Application.Helpers;
using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Domain.Entities;
using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.Application.UseCases;

/// <summary>
/// Saves a built room as one 360-degree render or AI photo from one spot: the browser's 360-degree 3D view and each object's box in
/// it go to the image model with the room in words (<see cref="PanoramaPrompt"/>). The photo is stored with the new room,
/// whose own photo is the view straight ahead cut out of it, so every view saved later shows exactly the same room. With
/// the 360-degree view's object masks, the photo's colors are brought back to the room as planned first, as a Generate
/// run's photos are (<see cref="IPhotoColors"/>), so its walls match theirs. The room goes into the plan's design, or a
/// replaced room's place, as a Generate run's room does. Made after a run's views instead (a Realistic run's), the photo
/// goes into their room, copying every object from its first photo, and that photo stays the room's. Real Automatic panoramas use one configured full-sphere edit.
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
/// <param name="catalog">Products used to reproduce the measured automatic guide.</param>
/// <param name="renderer">The private GPU panorama worker.</param>
/// <param name="panoramaSettings">Select the model once for the whole request.</param>
public sealed class GeneratePlanPanorama(
    IObjectCatalog catalog, IPlanRepository plans, IRoomRepository rooms, ICurrentUser currentUser, IAiProviders ai, IPanoramaImaging imaging, IFileStorage storage, TakeStore takes,
    PlanPhotos planPhotos, IPhotoColors colors, TimeProvider clock, IRoomPanoramaRenderer? renderer = null,
    PanoramaSettings? panoramaSettings = null)
{
    private readonly PanoramaSettings _panorama = panoramaSettings ?? new(true);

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

        var spot = request.Spot;
        var startYaw = request.StartYaw;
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

        var aiMode = run.Ai ?? plan.AiMode;
        var sphere = request.Scene is null && run.Look == PhotoLook.Automatic && aiMode == AiMode.Real;
        var measured = sphere && run.Palette is not null ? StarterLayout.PhotoItems(plan, run.Palette, catalog) : [];
        var guidePlan = measured.Count > 0 ? plan.WithPhotoLayout(measured) : plan;

        if (InputProblem(guidePlan, request, run) is { } problem)
        {
            return Result.Failure<Room>(problem);
        }

        var size = new PhotoSize(Constants.Panoramas.Width, Constants.Panoramas.Height);
        var styledScene = !sphere && UsesStyledScene(plan, run);
        var hosted = request.Scene is not null && run.Look == PhotoLook.Automatic && aiMode == AiMode.Real;
        var photo = hosted
            ? renderer is null ? Result.Failure<byte[]>("The 360° renderer is unavailable.") : await renderer.RenderAsync(request.Scene!, cancellationToken)
            : sphere ? await MakeSphereAsync(guidePlan, measured.Count > 0, existing, request, run, cancellationToken)
            : run.Look is PhotoLook.Render || styledScene
            ? Result.Success(request.GuidePng)
            : await MakeAiPhotoAsync(plan.ForPhoto(run.Palette), existing, request, run, cancellationToken);

        if (!photo.Succeeded)
        {
            return Result.Failure<Room>(photo.Error);
        }

        var picture = sphere
            ? imaging.PrepareSphere(photo.Value, request.MasksPng, _panorama, guidePlan.Items)
            : imaging.Prepare(photo.Value, size.Width, size.Height, hosted);

        if (!picture.Succeeded)
        {
            return Result.Failure<Room>(picture.Error);
        }

        var (panorama, quality) = hosted
            ? await EnhanceAsync(picture.Value, request, cancellationToken)
            : (picture.Value, string.Empty);
        var now = clock.GetUtcNow();
        var id = existing?.Id ?? Guid.CreateVersion7(now);
        var key = Constants.Rooms.PanoramaKey(id);
        var front = imaging.Cut(panorama.Content, new PanoramaView(startYaw, Constants.Panoramas.FrontPitch, Constants.Panoramas.FrontFov),
            Constants.Panoramas.ViewWidth, Constants.Panoramas.ViewHeight);

        using (var content = new MemoryStream(panorama.Content, writable: false))
        {
            await storage.SaveAsync(key, content, Constants.ContentTypes.Jpeg, cancellationToken);
        }

        var note = hosted ? Constants.Panoramas.ViewNote(startYaw) + quality : styledScene ? Constants.Panoramas.StyledSceneNote
            : run.Look is PhotoLook.Automatic && ReferenceEquals(photo.Value, request.GuidePng)
                ? Constants.Panoramas.GuideNote : Constants.Panoramas.ViewNote(startYaw);
        var stored = await takes.StoreAsync(id, front, note, null, cancellationToken, request.Style, run.Palette);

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

        room.UsePanorama(new Panorama(key, panorama.Width, panorama.Height, spot, startYaw));
        rooms.AddTake(stored.Value);
        await rooms.SaveChangesAsync(cancellationToken);

        await planPhotos.PlaceAsync(plan, room, replaced.Value, cancellationToken);

        return room;
    }

    /// <summary>One paid edit for the whole sphere. Keep an existing run's first still as its appearance reference.</summary>
    private async Task<Result<byte[]>> MakeSphereAsync(RoomPlan guide, bool temporary, Room? existing, PanoramaRequest request,
        PanoramaRun run, CancellationToken token)
    {
        var reference = await planPhotos.ReferenceAsync(existing, takes, token);
        var size = _panorama.NativeSize();

        if (_panorama.UseGptFlare)
        {
            var instructions = AutomaticSphere.Flare(guide, request, run.Palette!, temporary, reference is not null);
            return await ai.Images(AiMode.Real).GenerateAsync(request.GuidePng, reference, instructions, null, null, size, token);
        }

        var prompt = AutomaticSphere.Write(guide, request, run.Palette!, temporary, reference is not null);
        var boxes = request.Boxes?.Select(box => PlanPhotos.Layout(guide, box, reference is null ? null : run.ReferenceBoxes) with
        {
            Description = AutomaticSphere.Describe(guide.Items[box.Item], request.Style, run.Palette!, temporary, guide.RoomType),
        }).ToList();

        return await ai.Images(AiMode.Real).GenerateAsync(request.GuidePng, reference, prompt, null, boxes, size, token);
    }

    private const int DetailSize = 1024;

    /// <summary>Validate each view independently, then project both onto one unmodified GPU base in a single pass.</summary>
    private async Task<(PanoramaPicture Picture, string Quality)> EnhanceAsync(PanoramaPicture original, PanoramaRequest request, CancellationToken token)
    {
        const string rendered = " · 4K";
        var approved = new List<PanoramaFace>();
        var directions = new[] { (request.StartYaw, request.MasksPng), (request.StartYaw + 180, request.ReverseMask) };
        var prompt = $"Photograph this exact {request.Style} interior. Preserve every silhouette, color, shadow, " +
            "exposure, dark tones, camera, crop, artwork and straight line. Only refine the existing materials with realistic " +
            "grain, reflections, fabric and fine surface detail. Do not move or add objects. " + request.Instructions;

        foreach (var (heading, mask) in directions)
        {
            if (mask is null)
            {
                continue;
            }

            // Match detailMasks in render-package.ts. Cut always samples the same unedited 4K image.
            var view = new PanoramaView(heading > 180 ? heading - 360 : heading, -12, 100);
            var guide = imaging.Cut(original.Content, view, DetailSize, DetailSize);
            var size = new PhotoSize(DetailSize, DetailSize);
            var edit = await ai.Images(AiMode.Real).GenerateAsync(guide, null, prompt, null, null, size, token);

            if (edit.Succeeded && imaging.MatchesProjection(edit.Value, guide))
            {
                approved.Add(new PanoramaFace(edit.Value, view) { DetailMask = mask });
            }
        }

        if (approved.Count == 0)
        {
            return (original, rendered);
        }

        var result = imaging.Stitch(approved, original.Width, original.Height, original.Content);
        var direction = approved.Count == 2 ? "front + reverse" : approved[0].View.Yaw == request.StartYaw ? "front" : "reverse";

        return result.Succeeded ? (original with { Content = result.Value }, $"{rendered} + AI ({direction})") : (original, rendered);
    }

    /// <summary>Applies the selected AI look to a 360-degree capture.</summary>
    private async Task<Result<byte[]>> MakeAiPhotoAsync(RoomPlan plan, Room? existing, PanoramaRequest request, PanoramaRun run, CancellationToken cancellationToken)
    {
        var (guidePng, style, _, masksPng, instructions, boxes, _, _) = request;
        var size = new PhotoSize(Constants.Panoramas.Width, Constants.Panoramas.Height);
        // In a run's room, every object copies its look from the room's first photo, as a run's later views do.
        var reference = await planPhotos.ReferenceAsync(existing, takes, cancellationToken);

        if (run.Look == PhotoLook.Automatic)
        {
            return await MakeAutomaticPhotoAsync(plan, request, run, reference, cancellationToken);
        }

        var prompt = PanoramaPrompt.Write(plan, style, instructions, run.Look, reference is not null);
        var layout = boxes?.Select(box => PlanPhotos.Layout(plan, box, reference is null ? null : run.ReferenceBoxes)).ToList();
        prompt += Constants.Builder.Prompt.Palette(run.Palette);
        var photo = await ai.Images(run.Ai ?? plan.AiMode).GenerateAsync(guidePng, reference, prompt, null, layout, size, cancellationToken);

        if (!photo.Succeeded)
        {
            return photo;
        }

        return masksPng is null ? photo : Result.Success(colors.Correct(photo.Value, guidePng, masksPng, PhotoRegionsOf.Plan(plan)));
    }

    /// <summary>
    /// An automatic 360-degree photo: an ordinary photo along each of <see cref="Constants.Panoramas.Faces"/>, a few at a
    /// time, joined into it. Every photo copies the room's look from the run's first photo; without one, the photo
    /// nearest the start direction is made first and the others copy it.
    /// </summary>
    /// <param name="plan">The room, with the run's palette.</param>
    /// <param name="request">The views, style, instructions and start direction.</param>
    /// <param name="run">The run's palette and AI.</param>
    /// <param name="reference">The run's first photo, if any.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The 360-degree photo, or why it couldn't be made.</returns>
    private async Task<Result<byte[]>> MakeAutomaticPhotoAsync(RoomPlan plan, PanoramaRequest request, PanoramaRun run, byte[]? reference, CancellationToken cancellationToken)
    {
        var faces = Constants.Panoramas.Faces;
        var facePngs = request.FacePngs!;
        var measured = StarterLayout.PhotoItems(plan, run.Palette!, catalog);
        var objects = measured.Count > 0 ? measured : plan.Items;
        var images = ai.Images(run.Ai ?? plan.AiMode);
        var size = new PhotoSize(Constants.Panoramas.FaceWidth, Constants.Panoramas.FaceHeight);
        var photos = new byte[]?[faces.Count];
        var first = NearestFace(request.StartYaw);
        using var gate = new SemaphoreSlim(Constants.Panoramas.FaceConcurrency);

        // One view's photo, copying the room's look from another photo, if any.
        async Task<Result<byte[]>> MakeAsync(int face, byte[]? like)
        {
            var shown = objects.Where(item => InView(item, request.Spot, faces[face])).ToList();
            var design = Constants.Builder.Prompt.Automatic(plan, request.Style, run.Palette!, false, request.Instructions, shown, part: true);
            var look = like is null ? "" : $" {Constants.Panoramas.Prompt.FaceLook}";
            var only = Constants.Builder.Prompt.FaceObjects(shown.Select(item => item.Label).ToList());

            await gate.WaitAsync(cancellationToken);

            try
            {
                return await images.GenerateAsync(facePngs[face], like, $"{Constants.Panoramas.Prompt.Face}{look} {only}{design}", null, null, size, cancellationToken);
            }
            finally
            {
                gate.Release();
            }
        }

        if (reference is null)
        {
            var ahead = await MakeAsync(first, null);

            if (!ahead.Succeeded)
            {
                return ahead;
            }

            if (!imaging.MatchesProjection(ahead.Value, facePngs[first]))
            {
                return Result.Success(request.GuidePng);
            }

            reference = ahead.Value;
            photos[first] = ahead.Value;
        }

        var made = await Task.WhenAll(Enumerable.Range(0, faces.Count).Where(face => photos[face] is null).Select(async face => (Face: face, Photo: await MakeAsync(face, reference))));

        foreach (var (face, photo) in made)
        {
            if (!photo.Succeeded)
            {
                return photo;
            }

            if (!imaging.MatchesProjection(photo.Value, facePngs[face]))
            {
                return Result.Success(request.GuidePng);
            }

            photos[face] = photo.Value;
        }

        var joined = imaging.Stitch(faces.Select((view, face) => new PanoramaFace(photos[face]!, view)).ToList(),
            Constants.Panoramas.Width, Constants.Panoramas.Height, request.GuidePng);

        return joined.Succeeded ? joined : Result.Success(request.GuidePng);
    }

    /// <summary>
    /// Whether an object is in one of the automatic photo's views, across: any of its footprint's corners, or its middle,
    /// lies within the view's width, seen from the camera's spot (what is behind other objects counts too).
    /// </summary>
    /// <param name="item">The object.</param>
    /// <param name="spot">The camera's spot, in cm on the plan.</param>
    /// <param name="view">The view.</param>
    private static bool InView(PlanItem item, OutlinePoint spot, PanoramaView view)
    {
        var (halfWidth, halfDepth) = item.Rotation % 180 == 0 ? (item.Width / 2, item.Depth / 2) : (item.Depth / 2, item.Width / 2);
        var half = Math.Atan(Math.Tan(Constants.Panoramas.FaceFov * Math.PI / 360) * Constants.Panoramas.FaceWidth / Constants.Panoramas.FaceHeight) * 180 / Math.PI;
        var steps = Constants.Panoramas.FootprintSteps;
        // Points all over the footprint: a wide object close to the camera can fill a view with its corners and
        // middle outside it.
        var points = Enumerable.Range(0, (steps + 1) * (steps + 1))
            .Select(i => (X: item.X + halfWidth * (2d * (i % (steps + 1)) / steps - 1), Y: item.Y + halfDepth * (2d * (i / (steps + 1)) / steps - 1)));

        // Plan x is the scene's x and plan y its z; straight ahead (yaw 0) looks towards the back wall, -z.
        return points.Any(point =>
        {
            var yaw = Math.Atan2(point.X - spot.X, spot.Y - point.Y) * 180 / Math.PI;

            return Math.Abs(((yaw - view.Yaw) % 360 + 540) % 360 - 180) <= half;
        });
    }

    /// <summary>The view of <see cref="Constants.Panoramas.Faces"/> that looks nearest a direction.</summary>
    /// <param name="yaw">The direction, in degrees from the 360-degree photo's middle.</param>
    private static int NearestFace(double yaw)
    {
        return Enumerable.Range(0, Constants.Panoramas.Faces.Count)
            .MinBy(face => Math.Abs(((Constants.Panoramas.Faces[face].Yaw - yaw) % 360 + 540) % 360 - 180));
    }

    /// <summary>The kitchen pilot captures the styled scene directly to preserve geometry.</summary>
    private static bool UsesStyledScene(RoomPlan plan, PanoramaRun run)
    {
        return run.Look == PhotoLook.Automatic && plan.RoomType == RoomType.Kitchen;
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
        var (guidePng, style, spot, masksPng, instructions, boxes, startYaw, facePngs) = request;

        if (PlanPhotos.Problem(plan, guidePng, Constants.Panoramas.MaxGuideBytes, style, instructions, run.Look, run.Palette) is { } problem)
        {
            return problem;
        }

        if (!IsPanoramaPng(guidePng))
        {
            return Constants.Messages.PanoramaGuide;
        }

        if (run.Look == PhotoLook.Automatic && (run.Ai ?? plan.AiMode) != AiMode.Real && !UsesStyledScene(plan, run) && !FacesFit(facePngs))
        {
            return Constants.Messages.PanoramaFaces;
        }

        if (run.Look == PhotoLook.Automatic && (run.Ai ?? plan.AiMode) == AiMode.Real && request.Scene is null &&
            masksPng is not null && PngSize(masksPng) != (Constants.Panoramas.Width, Constants.Panoramas.Height))
        {
            return Constants.Messages.PhotoMasks;
        }

        if (masksPng?.Length > Constants.Builder.MaxMasksBytes ||
            (request.Scene is not null && masksPng is not null && PngSize(masksPng) != (DetailSize, DetailSize)) ||
            (request.ReverseMask is { } reverse && (request.Scene is null || reverse.Length > Constants.Builder.MaxMasksBytes ||
                PngSize(reverse) != (DetailSize, DetailSize))))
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
        return PngSize(image) is (int width, int height) && height > 0 && width == height * 2 && width <= Constants.Panoramas.Width;
    }

    /// <summary>Whether an automatic photo's views are one PNG of the right size per face, none too big.</summary>
    /// <param name="faces">The views.</param>
    private static bool FacesFit(IReadOnlyList<byte[]>? faces)
    {
        return faces?.Count == Constants.Panoramas.Faces.Count && faces.All(face =>
            face.Length <= Constants.Panoramas.MaxFaceBytes && PngSize(face) == (Constants.Panoramas.FaceWidth, Constants.Panoramas.FaceHeight));
    }

    /// <summary>A PNG's width and height, from its header.</summary>
    /// <param name="image">The image.</param>
    /// <returns>The size, or <c>null</c> when it isn't a PNG.</returns>
    private static (int Width, int Height)? PngSize(byte[] image)
    {
        ReadOnlySpan<byte> signature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

        if (image.Length < 24 || !image.AsSpan(0, 8).SequenceEqual(signature))
        {
            return null;
        }

        // The first chunk is IHDR: the width, then the height, as big-endian integers.
        return (BinaryPrimitives.ReadInt32BigEndian(image.AsSpan(16, 4)), BinaryPrimitives.ReadInt32BigEndian(image.AsSpan(20, 4)));
    }
}
