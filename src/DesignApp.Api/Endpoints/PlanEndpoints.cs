using DesignApp.Api.Helpers;
using DesignApp.Api.Requests;
using DesignApp.Api.Responses;
using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Application.UseCases;
using DesignApp.Domain.Entities;
using DesignApp.Domain.Exceptions;
using DesignApp.Domain.Objects;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

using static DesignApp.Domain.Constants;

namespace DesignApp.Api.Endpoints;

/// <summary>
/// The room builder: the common objects of each room type, the rooms users build (walls and objects), objects made
/// from descriptions, and photos generated from a room's 3D view.
/// </summary>
internal static class PlanEndpoints
{
    /// <summary>Maps the room builder's endpoints.</summary>
    /// <param name="api">The <c>/api</c> group.</param>
    public static RouteGroupBuilder MapPlanEndpoints(this RouteGroupBuilder api)
    {
        api.MapGet(Constants.Routes.BuilderCatalog, Catalog)
            .WithTags(Constants.OpenApi.PlansTag)
            .WithName("ListBuilderCatalog")
            .WithSummary("Lists the most common objects of a room type (`LivingRoom`, `Bedroom`…), with their usual sizes in centimetres and colors.");

        var plans = api.MapGroup(Constants.Routes.Plans).WithTags(Constants.OpenApi.PlansTag);

        plans.MapPost(Constants.Routes.Root, CreateAsync)
            .WithName("CreatePlan")
            .WithSummary("Starts a room to build: its type and walls (metres) and their colors, with no objects yet.")
            .WithDescription("An optional `ai` query (`Fake` or `Real`, where `GET /api/ai` allows it) sets the AI its descriptions and photos use. " +
                "An optional `designId` (one of the user's designs with room for another room) puts the room's photos into that design; " +
                "without one, an optional `newDesign` (`name`, `description`) is the new design they go into, made with the first photo.");
        plans.MapGet(Constants.Routes.Root, ListAsync)
            .WithName("ListPlans")
            .WithSummary("Lists the rooms the user builds, the most recently saved first, with how many objects and photos each has.");
        plans.MapGet(Constants.Routes.ById, GetAsync)
            .WithName("GetPlan")
            .WithSummary("Returns a built room with its walls and objects.");
        plans.MapGet(Constants.Routes.PlanRooms, ListRoomsAsync)
            .WithName("ListPlanRooms")
            .WithSummary("Lists the rooms holding a built room's photos, newest first.");
        plans.MapDelete(Constants.Routes.ById, DeleteAsync)
            .WithName("DeletePlan")
            .WithSummary("Deletes a built room. The rooms holding its photos stay, in their designs, without its 3D view.");
        plans.MapPut(Constants.Routes.ById, SaveAsync)
            .WithName("SavePlan")
            .WithSummary("Saves a built room as the user left it: name, walls, colors and objects (positions in centimetres from the back-left corner).");
        plans.MapPost(Constants.Routes.PlanDescribe, DescribeAsync)
            .WithName("DescribePlanObject")
            .WithSummary("Turns a description of an object into one that can be placed, with its size and color (the AI; Claude Haiku when real).")
            .WithDescription("The object isn't added to the room: place it, then save the room. With the real AI this is a paid call, so it is rate-limited.")
            .RequireRateLimiting(Constants.RateLimits.PaidAiPolicy);
        plans.MapPost(Constants.Routes.PlanPanorama, GeneratePanoramaAsync)
            .WithName("GeneratePlanPanorama")
            .WithSummary("Makes one 360-degree photo of the built room from its 360-degree 3D view (multipart field `guide`, a PNG twice as wide as it is tall) and returns the new room made from it.")
            .WithDescription("Form fields: `spotX` and `spotY` (where the camera stands, in cm on the plan), and optionally `startYaw` (which way its views start), `boxes` (each object's box in the 3D view), " +
                "`style`, `look` (`Exact` or `Realistic`), `instructions`, `replaces` (an older room of the plan the new room replaces), `roomId` and `referenceBoxes` (a run's room, which the photo goes into, every object copied from its first photo by its box there, to match the run's views) and a `masks` file (each pixel's object, as for Generate photo, " +
                "which brings the photo's colors back to the room as planned). The room's photo is the view straight ahead, cut from " +
                "the 360-degree photo; more views are saved from it without AI. With the real AI this is paid (a 4K photo), so it is rate-limited.")
            .DisableAntiforgery() // the cookies are SameSite=Lax, so another site's form posts arrive without them
            .RequireRateLimiting(Constants.RateLimits.PaidAiPolicy);

        plans.MapPost(Constants.Routes.PlanGenerate, GenerateAsync)
            .WithName("GeneratePlanRoom")
            .WithSummary("Makes a realistic photo of the built room from its 3D view (multipart field `guide`, a PNG) and returns the new room made from it.")
            .WithDescription("Optional form fields: `style` (AsBuilt, Modern, Scandinavian, Boho, Industrial, Japandi, MidCentury, Farmhouse, Coastal, Minimalist, Traditional, ArtDeco) " +
                "and `instructions` (the user's own words for the AI). Each object's decorations (such as cushions on a sofa) are named with it and drawn on it; nothing else is added. The prompt is written from the plan with every size and place; FLUX Kontext on fal.ai keeps the 3D view's layout. " +
                "The new room waits for the user to start its analysis. With the real AI this is paid, so it is rate-limited.")
            .DisableAntiforgery() // the cookies are SameSite=Lax, so another site's form posts arrive without them
            .RequireRateLimiting(Constants.RateLimits.PaidAiPolicy);

        return api;
    }

    /// <summary><c>GET /api/builder/catalog/{roomType}</c>: the common objects of a room type.</summary>
    /// <param name="roomType">The room type's name.</param>
    /// <param name="catalog">The catalog.</param>
    /// <param name="response">For the cache header.</param>
    /// <returns>200 with the objects, or 400 for an unknown room type.</returns>
    private static Results<Ok<List<CatalogObjectResponse>>, ProblemHttpResult> Catalog(string roomType, IObjectCatalog catalog, HttpResponse response)
    {
        if (!Enum.TryParse<RoomType>(roomType, ignoreCase: true, out var type) || !Enum.IsDefined(type))
        {
            return Problems.BadRequest(Domain.Constants.Messages.UnknownRoomType, Constants.Titles.InvalidRequest);
        }

        response.Headers.CacheControl = Constants.Http.CatalogCache;

        return TypedResults.Ok(catalog.ForRoom(type).Select(CatalogObjectResponse.From).ToList());
    }

    /// <summary><c>POST /api/plans</c>: starts a room to build.</summary>
    /// <param name="request">Its type, walls and colors.</param>
    /// <param name="ai">The optional <c>ai</c> query.</param>
    /// <param name="createPlan">The use case.</param>
    /// <param name="aiProviders">Says which AI may be chosen.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>201 with the plan, or 400.</returns>
    /// <exception cref="DomainException">The type, walls or colors are invalid (a 400).</exception>
    private static async Task<Results<Created<PlanResponse>, ProblemHttpResult>> CreateAsync(
        CreatePlanRequest request, [FromQuery] string? ai, CreatePlan createPlan, IAiProviders aiProviders, CancellationToken cancellationToken)
    {
        if (AiModeChoice.TryResolve(ai, aiProviders.Availability, out var aiMode) is { } problem)
        {
            return problem;
        }

        var plan = new NewPlan(request.Name ?? "", request.RoomType, request.Width, request.Length, request.Height,
            HexColor.Parse(request.WallColor ?? ""), HexColor.Parse(request.FloorColor ?? ""), request.FloorType, aiMode, request.Furnish,
            request.Finish?.ToDomain(), request.DesignId, request.NewDesign?.ToDomain(), request.FloorTiles);
        var created = await createPlan.HandleAsync(plan, cancellationToken);

        return created.Succeeded
            ? TypedResults.Created(Constants.Routes.PlanUrl(created.Value.Id), PlanResponse.From(created.Value))
            : Problems.BadRequest(created.Error, Constants.Titles.PlanDesignRefused);
    }

    /// <summary><c>GET /api/plans</c>: the rooms the user builds.</summary>
    /// <param name="getPlans">The use case.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>200 with the plans, the most recently saved first.</returns>
    private static async Task<Ok<List<PlanSummaryResponse>>> ListAsync(GetPlans getPlans, CancellationToken cancellationToken)
    {
        var summaries = await getPlans.HandleAsync(cancellationToken);

        return TypedResults.Ok(summaries.Select(PlanSummaryResponse.From).ToList());
    }

    /// <summary><c>GET /api/plans/{id}/rooms</c>: the rooms holding a built room's photos.</summary>
    /// <param name="id">The plan's id.</param>
    /// <param name="getPlanRooms">The use case.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>200 with the rooms, newest first, or 404.</returns>
    private static async Task<Results<Ok<List<RoomResponse>>, NotFound>> ListRoomsAsync(Guid id, GetPlanRooms getPlanRooms, CancellationToken cancellationToken)
    {
        var rooms = await getPlanRooms.HandleAsync(id, cancellationToken);

        return rooms is null ? TypedResults.NotFound() : TypedResults.Ok(rooms.Select(RoomResponse.From).ToList());
    }

    /// <summary><c>DELETE /api/plans/{id}</c>: deletes a built room; its photos' rooms stay.</summary>
    /// <param name="id">The plan's id.</param>
    /// <param name="deletePlan">The use case.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>204, or 404 when the user has no such plan.</returns>
    private static async Task<Results<NoContent, NotFound>> DeleteAsync(Guid id, DeletePlan deletePlan, CancellationToken cancellationToken)
    {
        var deleted = await deletePlan.HandleAsync(id, cancellationToken);

        return deleted ? TypedResults.NoContent() : TypedResults.NotFound();
    }

    /// <summary><c>GET /api/plans/{id}</c>: a built room.</summary>
    /// <param name="id">The plan's id.</param>
    /// <param name="guidePalette">Optional four swatches for a transient, furnished 3D guide.</param>
    /// <param name="getPlan">The use case.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>200 with the plan, or 404.</returns>
    private static async Task<Results<Ok<PlanResponse>, ProblemHttpResult, NotFound>> GetAsync(Guid id, string? guidePalette, GetPlan getPlan, CancellationToken cancellationToken)
    {
        if (!PhotoPalette.TryRead(guidePalette, out var palette))
        {
            return Problems.BadRequest(Application.Constants.Messages.InvalidPhotoPalette, Constants.Titles.GenerateFailed);
        }

        var plan = await getPlan.HandleAsync(id, palette, cancellationToken);

        return plan is null ? TypedResults.NotFound() : TypedResults.Ok(PlanResponse.From(plan));
    }

    /// <summary><c>PUT /api/plans/{id}</c>: saves a built room.</summary>
    /// <param name="id">The plan's id.</param>
    /// <param name="request">Its name, walls, colors and objects.</param>
    /// <param name="savePlan">The use case.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>200 with the plan, 400, or 404.</returns>
    /// <exception cref="DomainException">The walls, colors or objects are invalid (a 400).</exception>
    private static async Task<Results<Ok<PlanResponse>, NotFound>> SaveAsync(Guid id, SavePlanRequest request, SavePlan savePlan, CancellationToken cancellationToken)
    {
        var items = (request.Items ?? []).Select(ToItem).ToList();
        var outline = request.Outline is { } corners
            ? new RoomOutline(corners.Select(c => new OutlinePoint(c.X, c.Y)))
            : RoomPlan.RectangleOutline(request.Width, request.Length);
        var view = new PlanView(request.View, request.Corner, request.CameraSpot is { } spot ? new OutlinePoint(spot.X, spot.Y) : null);
        var plan = await savePlan.HandleAsync(id, request.Name ?? "", outline, request.Height,
            HexColor.Parse(request.WallColor ?? ""), HexColor.Parse(request.FloorColor ?? ""), request.FloorType, view, items, request.Finish?.ToDomain(),
            cancellationToken);

        return plan is null ? TypedResults.NotFound() : TypedResults.Ok(PlanResponse.From(plan));
    }

    /// <summary><c>POST /api/plans/{id}/describe</c>: an object from a description.</summary>
    /// <param name="id">The plan's id.</param>
    /// <param name="request">The description.</param>
    /// <param name="describe">The use case.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>200 with the object, 400 when it can't be made, or 404.</returns>
    private static async Task<Results<Ok<CatalogObjectResponse>, ProblemHttpResult, NotFound>> DescribeAsync(
        Guid id, DescribeObjectRequest request, DescribePlanObject describe, CancellationToken cancellationToken)
    {
        var outcome = await describe.HandleAsync(id, request.Description, cancellationToken);

        if (outcome is null)
        {
            return TypedResults.NotFound();
        }

        return outcome.Succeeded
            ? TypedResults.Ok(CatalogObjectResponse.From(outcome.Value))
            : Problems.BadRequest(outcome.Error, Constants.Titles.DescribeFailed);
    }

    /// <summary><c>POST /api/plans/{id}/generate</c>: a photo of the built room, as a new room.</summary>
    /// <param name="id">The plan's id.</param>
    /// <param name="form">The form: the 3D view and its optional masks, and the fields that steer the photo (see <see cref="GenerateForm"/>).</param>
    /// <param name="aiProviders">Says which AI may be chosen.</param>
    /// <param name="generate">The use case.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>200 with the room, 400 when no photo could be made, or 404.</returns>
    private static async Task<Results<Ok<RoomResponse>, ProblemHttpResult, NotFound>> GenerateAsync(
        Guid id, [AsParameters] GenerateForm form, IAiProviders aiProviders, GeneratePlanRoom generate, CancellationToken cancellationToken)
    {
        var problem = PhotoFormReader.Read(form, aiProviders, Application.Constants.Builder.MaxGuideBytes, Application.Constants.Messages.GuideImage, out var input);

        if (problem is not null)
        {
            return problem;
        }

        if (!PhotoFormReader.TryReadChoice(form.Corner, ViewCorner.None, out var spot) || !PhotoFormReader.TryReadChoice(form.ReferenceCorner, ViewCorner.None, out var firstSpot))
        {
            return PhotoFormReader.Fail(Application.Constants.Messages.PhotoShot);
        }

        var shot = form.View is { } wall ? new PlanShot(wall, spot) : null;
        var source = form.ReferenceView is { } firstWall ? new PlanShot(firstWall, firstSpot) : null;
        var bytes = await PhotoFormReader.ReadAllAsync(form.Guide, cancellationToken);
        var masksBytes = form.Masks is null ? null : await PhotoFormReader.ReadAllAsync(form.Masks, cancellationToken);
        var run = new PhotoRun(form.RoomId, form.Note, form.Replaces, input.InReference, input.Look, form.ProductReferences == true, input.Ai, input.Palette, source);
        var request = new PlanPhotoRequest(bytes, input.Style, masksBytes, form.Instructions, form.Seed, input.Layout, shot);
        var outcome = await generate.HandleAsync(id, request, run, cancellationToken);

        return ToRoomResult(outcome);
    }

    /// <summary><c>POST /api/plans/{id}/panorama</c>: a 360-degree photo of the built room, as a new room.</summary>
    /// <param name="id">The plan's id.</param>
    /// <param name="form">The form: the 360-degree 3D view and its optional masks, where the camera stands, and the fields that steer the photo (see <see cref="PanoramaForm"/>).</param>
    /// <param name="aiProviders">Says which AI may be chosen.</param>
    /// <param name="generate">The use case.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>200 with the room, 400 when no photo could be made, or 404.</returns>
    private static async Task<Results<Ok<RoomResponse>, ProblemHttpResult, NotFound>> GeneratePanoramaAsync(
        Guid id, [AsParameters] PanoramaForm form, IAiProviders aiProviders, GeneratePlanPanorama generate, CancellationToken cancellationToken)
    {
        var problem = PhotoFormReader.Read(form, aiProviders, Application.Constants.Panoramas.MaxGuideBytes, Application.Constants.Messages.PanoramaGuide, out var input);

        if (problem is not null)
        {
            return problem;
        }

        var scene = form.Files?.GetFile("scene");
        var reverse = form.Files?.GetFile("reverseMask");

        if (reverse is not null && (scene is null || reverse.Length is 0 or > Application.Constants.Builder.MaxMasksBytes))
        {
            return Problems.BadRequest(Application.Constants.Messages.PhotoMasks, Constants.Titles.GenerateFailed);
        }

        if (scene is { Length: > 6000000 or 0 })
        {
            return Problems.BadRequest("The compressed room must be at most 6 MB.", Constants.Titles.GenerateFailed);
        }

        var faceFiles = form.Files?.GetFiles(Constants.Http.PanoramaFacesField) ?? [];

        if (faceFiles.Count > Application.Constants.Panoramas.Faces.Count || faceFiles.Any(file => file.Length > Application.Constants.Panoramas.MaxFaceBytes))
        {
            return Problems.BadRequest(Application.Constants.Messages.PanoramaFaces, Constants.Titles.GenerateFailed);
        }

        var spot = new OutlinePoint(form.SpotX, form.SpotY);
        var bytes = await PhotoFormReader.ReadAllAsync(form.Guide, cancellationToken);
        var masksBytes = form.Masks is null ? null : await PhotoFormReader.ReadAllAsync(form.Masks, cancellationToken);
        var faces = new List<byte[]>();

        foreach (var file in faceFiles)
        {
            faces.Add(await PhotoFormReader.ReadAllAsync(file, cancellationToken));
        }

        var run = new PanoramaRun(form.Replaces, input.Look, form.RoomId, input.InReference, input.Ai, input.Palette);
        var request = new PanoramaRequest(bytes, input.Style, spot, masksBytes, form.Instructions, input.Layout, form.StartYaw ?? 0, faces.Count == 0 ? null : faces)
        {
            ReverseMask = reverse is null ? null : await PhotoFormReader.ReadAllAsync(reverse, cancellationToken),
            Scene = scene is null ? null : await PhotoFormReader.ReadAllAsync(scene, cancellationToken),
        };
        var outcome = await generate.HandleAsync(id, request, run, cancellationToken);

        return ToRoomResult(outcome);
    }

    /// <summary>A photo use case's outcome as the endpoint's result.</summary>
    /// <param name="outcome">The new room, a failure the user can read, or <c>null</c> when the user has no such plan.</param>
    /// <returns>200 with the room, 400 with why no photo could be made, or 404.</returns>
    private static Results<Ok<RoomResponse>, ProblemHttpResult, NotFound> ToRoomResult(Result<Room>? outcome)
    {
        if (outcome is null)
        {
            return TypedResults.NotFound();
        }

        return outcome.Succeeded
            ? TypedResults.Ok(RoomResponse.From(outcome.Value))
            : Problems.BadRequest(outcome.Error, Constants.Titles.GenerateFailed);
    }

    /// <summary>An object of a request as a domain object.</summary>
    /// <param name="item">The object as sent.</param>
    /// <exception cref="DomainException">Its name, size, position, shape, turn, outline, decorations or color is invalid.</exception>
    private static PlanItem ToItem(PlanItemRequest item)
    {
        return new PlanItem(item.Label ?? "", item.Shape, item.X, item.Y, item.Width, item.Depth, item.Height, item.Rotation, HexColor.Parse(item.Color ?? ""),
            item.Wall, item.Elevation, item.Form, item.Parts?.ToDomain(), item.Decorations is null ? null : new ItemDecorations(item.Decorations), item.Material,
            item.Covering?.ToDomain(), item.Worktop?.ToDomain(), item.Lit, item.Sheen, item.Style, item.ProductId,
            item.Kitchen?.ToDomain(), item.PhotoInstructions, item.Stairs?.ToDomain());
    }
}
