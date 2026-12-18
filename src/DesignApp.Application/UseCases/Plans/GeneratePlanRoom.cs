using DesignApp.Application.Helpers;
using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Domain.Entities;

using static DesignApp.Domain.Constants;

namespace DesignApp.Application.UseCases;

/// <summary>
/// Saves a built room as a direct render or as an AI photo: the prompt is written from the plan with its exact sizes and positions
/// (<see cref="PlanPrompt"/>), and the image model turns the room's simple 3D view into a photo with that layout. The
/// photos of one Generate run are one room: the first makes the room (its photo, the room's), the others are added to
/// it to choose from, each made with the run's first photo as a reference: the objects it shows are copied from it, so
/// every view has the same furniture, materials and decorations. Its analysis waits until the user starts it (with the
/// real AI it costs money). A signed-in user's
/// room goes into the plan's own design, or, when the run replaces an older room of the plan (Edit in 3D on a design's
/// page), into that room's place, and the old room is deleted. With the 3D view's object masks, the photo's colors are
/// brought back to the room as planned before it is stored (<see cref="IPhotoColors"/>).
/// </summary>
/// <param name="plans">Where plans are stored.</param>
/// <param name="rooms">Where rooms and their photos are stored.</param>
/// <param name="currentUser">The signed-in user or guest.</param>
/// <param name="ai">The AI providers.</param>
/// <param name="takes">Stores the photos.</param>
/// <param name="planPhotos">Checks the request, and puts the room into the plan's design or a replaced room's place.</param>
/// <param name="colors">Brings the photo's colors back to the room as planned.</param>
/// <param name="clock">When the room is made.</param>
/// <param name="productReferenceSheet">Packs reliable product crops from preceding views.</param>
/// <param name="uploadedPhotoReferences">Packs the marked product images from the catalog.</param>
/// <param name="catalog">Products used to reproduce the measured automatic guide.</param>
/// <param name="kitchenAlignment">Registers eligible kitchen photos to the measured guide.</param>
public sealed class GeneratePlanRoom(
    IObjectCatalog catalog, IPlanRepository plans, IRoomRepository rooms, ICurrentUser currentUser, IAiProviders ai, TakeStore takes, PlanPhotos planPhotos, IPhotoColors colors,
    TimeProvider clock, IProductReferenceSheet productReferenceSheet, UploadedPhotoReferences uploadedPhotoReferences, IKitchenPhotoAlignment? kitchenAlignment = null)
{
    /// <summary>Generates the photo and the room.</summary>
    /// <param name="planId">The plan.</param>
    /// <param name="request">The 3D view, style, instructions, seed, object boxes and shot the photo is made from.</param>
    /// <param name="run">The Generate run it belongs to, what it is, and the room it replaces, if any.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The room, a failure the user can read, or <c>null</c> when the user has no such plan.</returns>
    public async Task<Result<Room>?> HandleAsync(Guid planId, PlanPhotoRequest request, PhotoRun run, CancellationToken cancellationToken)
    {
        var plan = await plans.FindAsync(planId, currentUser.Id, cancellationToken);

        if (plan is null)
        {
            return null;
        }

        var room = run.RoomId is Guid id ? await rooms.FindAsync(id, currentUser.Id, cancellationToken) : null;
        // Only the run's first photo makes a room, which can replace an older one.
        var replaced = await planPhotos.ReplacedAsync(plan, run.RoomId is null ? run.Replaces : null, cancellationToken);

        if (run.RoomId is not null && room?.PlanId != plan.Id)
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

        var aiMode = run.Ai ?? plan.AiMode;
        var photo = run.Look is PhotoLook.Render
            ? Result.Success(request.GuidePng)
            : await MakeAiPhotoAsync(plan.ForPhoto(run.Palette), room, request, run, cancellationToken);

        if (!photo.Succeeded)
        {
            return Result.Failure<Room>(photo.Error);
        }

        var newId = room?.Id ?? Guid.CreateVersion7(clock.GetUtcNow());
        var rendered = run.Look is PhotoLook.Render;
        var stored = await takes.StoreAsync(newId, photo.Value, run.Note ?? "", null, cancellationToken, rendered ? null : request.Style, rendered ? null : run.Palette);

        if (!stored.Succeeded)
        {
            return Result.Failure<Room>(stored.Error);
        }

        if (room is null)
        {
            await takes.UseAsRoomPhotoAsync(stored.Value, cancellationToken);
            room = Room.FromPlan(newId, currentUser.Id, Constants.Rooms.PhotoKey(newId), stored.Value, clock.GetUtcNow(), aiMode, plan.Id);
            rooms.Add(room);
        }

        rooms.AddTake(stored.Value);
        await rooms.SaveChangesAsync(cancellationToken);

        await planPhotos.PlaceAsync(plan, room, replaced.Value, cancellationToken);

        return room;
    }

    /// <summary>Applies an AI look, with any reference and color correction, to one captured view.</summary>
    private async Task<Result<byte[]>> MakeAiPhotoAsync(RoomPlan plan, Room? room, PlanPhotoRequest request, PhotoRun run, CancellationToken cancellationToken)
    {
        var (guidePng, style, masksPng, instructions, seed, boxes, shot) = request;
        if (run.Look == PhotoLook.Automatic)
        {
            var first = await planPhotos.ReferenceAsync(room, takes, cancellationToken);
            var measured = StarterLayout.PhotoItems(plan, run.Palette!, catalog);
            var items = measured.Count > 0 ? measured : plan.Items;

            if (!PlanPhotos.FitAll(boxes, items.Count))
            {
                return Result.Failure<byte[]>(Constants.Messages.PhotoBoxes);
            }

            var design = Constants.Builder.Prompt.Automatic(plan, style, run.Palette!, first is not null, instructions, measured)
                + Constants.Builder.Prompt.AutomaticFrame(items, boxes);
            if (first is not null)
            {
                design = PlanPrompt.AutomaticCamera(plan, shot ?? new PlanShot(plan.View, plan.Corner), run.ReferenceShot) + design;
            }

            var mode = run.Ai ?? plan.AiMode;
            var generator = ai.Images(mode);
            var generated = await generator.GenerateAsync(guidePng, first, design, seed, null, null, cancellationToken);
            var viewForAlignment = shot ?? new PlanShot(plan.View, plan.Corner);
            var island = boxes?.FirstOrDefault(box => !box.Occluded && measured.Count > box.Item &&
                measured[box.Item].Label.Contains(Constants.Builder.Layout.IslandWord, StringComparison.OrdinalIgnoreCase));

            if (!generated.Succeeded || mode != AiMode.Real || kitchenAlignment is null || plan.RoomType != RoomType.Kitchen ||
                viewForAlignment.View != (int)PlanWall.Back || viewForAlignment.Corner != ViewCorner.None || island is null ||
                kitchenAlignment.Align(generated.Value, guidePng, island, cancellationToken) is not { } registered)
            {
                return generated;
            }

            var finish = Constants.Builder.Prompt.KitchenAlignment(plan, style, run.Palette!);
            var polished = await generator.GenerateAsync(registered, guidePng, finish, seed, null, null, cancellationToken);

            return polished.Succeeded ? polished : generated;
        }

        var view = shot ?? new PlanShot(plan.View, plan.Corner);
        var realistic = run.Look is PhotoLook.Realistic;
        var hasUploads = realistic && plan.Items.Any(item => item.ProductId.HasValue);
        // Uploads carry their own appearance. A full previous room photo competes with the current camera.
        var reference = hasUploads ? null : await planPhotos.ReferenceAsync(room, takes, cancellationToken);
        var hasOcclusion = realistic && boxes?.Any(box => box.Occluded) is true;
        var cropReferences = realistic && room is not null &&
            (run.ProductReferences || hasOcclusion || run.ReferenceBoxes?.Any(box => box.Occluded) is true);
        var useVisibility = hasUploads || hasOcclusion || cropReferences;
        var sourceBoxes = hasUploads ? null : cropReferences ? run.ReferenceBoxes?.Where(box => !box.Occluded).ToArray() : run.ReferenceBoxes;
        IReadOnlyList<ItemBox>? target = useVisibility ? boxes?.DistinctBy(box => box.Item).ToArray() : boxes;
        var placed = useVisibility ? target?.Where(box => !box.Occluded).ToArray() : target;
        IReadOnlyList<LayoutBox>? layout = placed?.Select(box => PlanPhotos.Layout(plan, box, sourceBoxes, view)).ToArray();
        ProductReferenceSheet? sheet = null;

        if (hasUploads && placed is not null && layout is not null)
        {
            sheet = await uploadedPhotoReferences.BuildAsync(plan, placed, layout, cancellationToken);
            reference = sheet?.Image;
            layout = sheet?.Layout ?? layout;
        }
        else if (cropReferences)
        {
            sheet = reference is not null && layout is not null && run.ReferenceBoxes is { } source
                ? productReferenceSheet.Build(reference, layout, source) : null;
            reference = sheet?.Image;
            layout = sheet?.Layout ?? layout?.Select(box => box with { FromReference = null }).ToArray();
        }

        var prompt = PlanPrompt.Write(plan, style, instructions, shot, reference is not null, run.Look, sheet is not null,
            useVisibility ? target : null, hasUploads && sheet is not null);
        prompt += Constants.Builder.Prompt.Palette(run.Palette);
        var photo = await ai.Images(run.Ai ?? plan.AiMode).GenerateAsync(guidePng, reference, prompt, seed, layout, null, cancellationToken);

        if (!photo.Succeeded)
        {
            return photo;
        }

        return masksPng is null ? photo : Result.Success(colors.Correct(photo.Value, guidePng, masksPng,
            PhotoRegionsOf.Plan(plan) with { CheckGuideAlignment = true }));
    }

    /// <summary>
    /// What is wrong with a photo's inputs for a plan, checked before any paid work: the note's length, the guide, style
    /// and instructions (<see cref="PlanPhotos.Problem"/>), the seed, the masks' size, the object boxes and the shot.
    /// </summary>
    /// <param name="plan">The plan the photo is made of.</param>
    /// <param name="request">The photo's inputs.</param>
    /// <param name="run">The Generate run it belongs to.</param>
    /// <returns>The message for the user, or <c>null</c> when the inputs are fine.</returns>
    private static string? InputProblem(RoomPlan plan, PlanPhotoRequest request, PhotoRun run)
    {
        bool Invalid(PlanShot? shot) => shot is not null && (shot.View < 0 || shot.View >= plan.Outline.Walls.Count || !Enum.IsDefined(shot.Corner));

        if ((run.Note?.Trim().Length ?? 0) > Domain.Constants.Rooms.MaxTakeNoteLength)
        {
            return Constants.Messages.PhotoNote;
        }

        if (PlanPhotos.Problem(plan, request.GuidePng, Constants.Builder.MaxGuideBytes, request.Style, request.Instructions, run.Look, run.Palette) is { } problem)
        {
            return problem;
        }

        if (request.Seed < 0)
        {
            return Constants.Messages.PhotoSeed;
        }

        if (request.MasksPng?.Length > Constants.Builder.MaxMasksBytes)
        {
            return Constants.Messages.PhotoMasks;
        }

        if ((run.Look != PhotoLook.Automatic && !PlanPhotos.FitAll(request.Boxes, plan.Items.Count)) ||
            !PlanPhotos.FitAll(run.ReferenceBoxes, plan.Items.Count))
        {
            return Constants.Messages.PhotoBoxes;
        }

        if (Invalid(request.Shot) || Invalid(run.ReferenceShot))
        {
            return Constants.Messages.PhotoShot;
        }

        return null;
    }
}
