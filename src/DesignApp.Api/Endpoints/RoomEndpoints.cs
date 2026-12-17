using DesignApp.Api.Helpers;
using DesignApp.Api.Requests;
using DesignApp.Api.Responses;
using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Application.UseCases;
using DesignApp.Domain.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using static DesignApp.Domain.Constants;

namespace DesignApp.Api.Endpoints;

/// <summary>The <c>/api/rooms</c> endpoints: upload a room photo, read a room and its photos, choose and change them, and read a photo into a plan.</summary>
internal static class RoomEndpoints
{
    /// <summary>Maps the room endpoints under <c>/rooms</c>.</summary>
    /// <param name="api">The <c>/api</c> route group.</param>
    /// <returns>The same group, for chaining.</returns>
    public static RouteGroupBuilder MapRoomEndpoints(this RouteGroupBuilder api)
    {
        var rooms = api.MapGroup(Constants.Routes.Rooms).WithTags(Constants.OpenApi.RoomsTag);

        rooms.MapPost(Constants.Routes.Root, UploadAsync)
            .WithName("UploadRoom")
            .WithSummary("Uploads a room photo and creates a room for it.")
            .WithDescription($"Send the photo as multipart form data in a field named `photo`. JPEG, PNG or WebP up to {Application.Constants.Photos.MaxUploadMegabytes} MB. " +
                "An optional `ai` field chooses `Fake` or `Real` where `GET /api/ai` allows it; the room's later steps (reading it into a plan) use that AI. " +
                "Nothing runs on the photo yet: read it into a room plan with `POST /api/rooms/{id}/plan`.")
            .DisableAntiforgery() // the cookies are SameSite=Lax, so another site's form posts arrive without them
            .RequireRateLimiting(Constants.RateLimits.UploadsPolicy);

        rooms.MapGet(Constants.Routes.ById, GetAsync)
            .WithName("GetRoom")
            .WithSummary("Returns a room: its photo, its size, and the plan, photos or panorama it has.");

        rooms.MapGet(Constants.Routes.RoomPhoto, GetPhotoAsync)
            .WithName("GetRoomPhoto")
            .WithSummary($"Returns the room's photo as stored: upright, at most {Application.Constants.Photos.MaxLongEdge} px, without metadata.");

        rooms.MapGet(Constants.Routes.RoomPanorama, GetPanoramaAsync)
            .WithName("GetRoomPanorama")
            .WithSummary("Returns the room's 360-degree photo: an equirectangular JPEG twice as wide as it is tall, its middle facing the room.")
            .WithDescription("It never changes, so it can be cached for good.");

        rooms.MapPost(Constants.Routes.RoomPanoramaViews, SavePanoramaViewAsync)
            .WithName("SaveRoomPanoramaView")
            .WithSummary("Cuts a view (`yaw`, `pitch`, `fov` in degrees) out of the room's 360-degree photo and adds it to the room's photos.")
            .WithDescription("No AI is involved: every view comes from the same photo, so the room looks the same in all of them.");

        rooms.MapGet(Constants.Routes.RoomTakes, GetTakesAsync)
            .WithName("GetRoomTakes")
            .WithSummary("Lists the room's photos to choose from (a room builder run's photos and their AI changes), oldest first.");

        rooms.MapGet(Constants.Routes.RoomTakePhoto, GetTakePhotoAsync)
            .WithName("GetRoomTakePhoto")
            .WithSummary("Returns one of the room's photos to choose from.")
            .WithDescription("Each photo never changes, so it can be cached for good.");

        rooms.MapPost(Constants.Routes.RoomTakeChange, ChangeTakeAsync)
            .WithName("ChangeRoomTake")
            .WithSummary("Has the room's AI make a new version of one of its photos with a change in the user's words (`instructions`).")
            .WithDescription("The new photo is added to the room's photos; the room's own photo stays as it is. With the real AI this is a paid call, so it is rate-limited.")
            .RequireRateLimiting(Constants.RateLimits.PaidAiPolicy);

        rooms.MapPost(Constants.Routes.RoomRedesign, RedesignAsync)
            .WithName("RedesignRoom")
            .WithSummary("Has the room's AI redesign its photo: a style, a color palette, the parts that may change and the user's words.")
            .WithDescription("The result is added to the room's photos (the first time, after the photo as uploaded). With the real AI this is a paid call, so it is rate-limited.")
            .RequireRateLimiting(Constants.RateLimits.PaidAiPolicy);

        rooms.MapPut(Constants.Routes.RoomTakeNote, DescribeTakeAsync)
            .WithName("DescribeRoomTake")
            .WithSummary("Writes or changes the description of one of the room's photos (`note`); empty clears it.");

        rooms.MapPost(Constants.Routes.RoomTakeChoice, ChooseTakeAsync)
            .WithName("ChooseRoomTake")
            .WithSummary("Makes one of the room's photos the room's photo, the one its designs and lists show.");

        rooms.MapDelete(Constants.Routes.RoomTake, DeleteTakeAsync)
            .WithName("DeleteRoomTake")
            .WithSummary("Deletes one of the room's photos, with its file; when it is the room's photo, the next one becomes the room's photo.")
            .WithDescription("A room keeps at least one photo: deleting the last one is refused (remove the room from its design instead).");

        rooms.MapPost(Constants.Routes.RoomPlan, BuildPlanAsync)
            .WithName("BuildPlanFromRoom")
            .WithSummary("Reads the room's photo into a new room plan, to change in the room builder and photograph again.")
            .WithDescription("The room's AI reads the room's type, size, surfaces and objects (from the builder's catalog) from the photo; overlapping " +
                "objects are moved apart and wall-side furniture is pushed against its wall. Objects that fit nowhere are left out and listed. " +
                "The plan is linked to the room. With the real AI it is one Claude call. An optional body names the design its photos go into: " +
                "`designId` (one of the user's designs with room for another room), or a `newDesign` (`name`, `description`) made with the first photo.")
            .RequireRateLimiting(Constants.RateLimits.PaidAiPolicy);

        rooms.MapPost(Constants.Routes.RoomPlanDesign, SaveToPlanDesignAsync)
            .WithName("SaveRoomToPlanDesign")
            .WithSummary("Puts a room of a room plan's photos into the plan's own design (made, named after the plan, when it has none).")
            .RequireAuthorization();

        rooms.MapPut(Constants.Routes.Public, SetPublicAsync)
            .WithName("SetRoomPublic")
            .WithSummary("Shows the room's photos to everyone in the gallery, or takes them out again. Needs an account.")
            .RequireAuthorization();

        api.MapGet(Constants.Routes.Ai, (IAiProviders aiProviders) => TypedResults.Ok(AiAvailabilityResponse.From(aiProviders.Availability)))
            .WithTags(Constants.OpenApi.RoomsTag)
            .WithName("GetAiAvailability")
            .WithSummary("Says which AI the uploads use, and whether each upload may choose between the fake and the real AI.");

        return api;
    }

    /// <summary><c>POST /api/rooms/{id}/plan</c>: the room's photo read into a new plan.</summary>
    /// <param name="id">The room's id.</param>
    /// <param name="request">The optional body: the design the plan's photos go into, or a new one.</param>
    /// <param name="build">The use case.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    private static async Task<Results<Created<PhotoPlanResponse>, ProblemHttpResult, NotFound>> BuildPlanAsync(Guid id, BuildPlanRequest? request,
        BuildPlanFromRoom build, CancellationToken cancellationToken)
    {
        var outcome = await build.HandleAsync(id, request?.DesignId, request?.NewDesign?.ToDomain(), cancellationToken);

        if (outcome is null)
        {
            return TypedResults.NotFound();
        }

        return outcome.Succeeded
            ? TypedResults.Created(Constants.Routes.PlanUrl(outcome.Value.Plan.Id), PhotoPlanResponse.From(outcome.Value))
            : Problems.BadRequest(outcome.Error, Constants.Titles.PhotoPlanFailed);
    }

    /// <summary><c>POST /api/rooms</c>: validates and stores the photo, then creates the room.</summary>
    /// <param name="photo">The uploaded file from the <c>photo</c> form field.</param>
    /// <param name="ai">The optional <c>ai</c> form field: Fake or Real.</param>
    /// <param name="aiProviders">Says which AI modes may be used.</param>
    /// <param name="uploadRoom">The use case that processes and stores the photo.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>201 with the new room, 400 for an unusable photo, or 413 when it is too large.</returns>
    private static async Task<Results<Created<RoomResponse>, ProblemHttpResult>> UploadAsync(
        IFormFile photo, [FromForm] string? ai, UploadRoom uploadRoom, IAiProviders aiProviders,
        CancellationToken cancellationToken)
    {
        if (AiModeChoice.TryResolve(ai, aiProviders.Availability, out var aiMode) is { } problem)
        {
            return problem;
        }

        if (photo.Length > Application.Constants.Photos.MaxUploadBytes)
        {
            return Problems.Problem(
                Constants.Messages.PhotoTooLarge,
                StatusCodes.Status413PayloadTooLarge,
                Constants.Titles.PhotoTooLarge);
        }

        await using var content = photo.OpenReadStream();
        var result = await uploadRoom.HandleAsync(content, cancellationToken, aiMode);

        if (!result.Succeeded)
        {
            return Problems.BadRequest(result.Error, Constants.Titles.InvalidPhoto);
        }

        var room = result.Value;

        return TypedResults.Created(Constants.Routes.RoomUrl(room.Id), RoomResponse.From(room));
    }

    /// <summary><c>GET /api/rooms/{id}</c>: returns one of the current user's rooms.</summary>
    /// <param name="id">The room's id.</param>
    /// <param name="getRoom">The use case that loads the room.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>200 with the room, or 404 when the user has no room with that id.</returns>
    private static async Task<Results<Ok<RoomResponse>, NotFound>> GetAsync(
        Guid id, GetRoom getRoom, CancellationToken cancellationToken)
    {
        var room = await getRoom.HandleAsync(id, cancellationToken);

        return room is null ? TypedResults.NotFound() : TypedResults.Ok(RoomResponse.From(room));
    }

    /// <summary><c>GET /api/rooms/{id}/photo</c>: streams the room's stored photo.</summary>
    /// <param name="id">The room's id.</param>
    /// <param name="getRoom">The use case that loads the room.</param>
    /// <param name="storage">Where the photo file is stored.</param>
    /// <param name="response">Used to set the caching headers.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>200 with the JPEG, or 404 when the room or its file is missing.</returns>
    private static async Task<Results<FileStreamHttpResult, NotFound>> GetPhotoAsync(
        Guid id, GetRoom getRoom, IFileStorage storage, HttpResponse response, CancellationToken cancellationToken)
    {
        var room = await getRoom.HandleAsync(id, cancellationToken);

        return room is null ? TypedResults.NotFound() : await ImmutableFiles.StreamAsync(room.PhotoKey, storage, response, cancellationToken);
    }

    /// <summary><c>PUT /api/rooms/{id}/public</c>: makes the room's photos public or private.</summary>
    /// <param name="id">The room's id.</param>
    /// <param name="request">Whether it is public.</param>
    /// <param name="setPublic">The use case.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>200 with the room, or 404.</returns>
    private static async Task<Results<Ok<RoomResponse>, NotFound>> SetPublicAsync(Guid id, SetPublicRequest request, SetRoomPublic setPublic, CancellationToken cancellationToken)
    {
        var room = await setPublic.HandleAsync(id, request.IsPublic, cancellationToken);

        return room is null ? TypedResults.NotFound() : TypedResults.Ok(RoomResponse.From(room));
    }

    /// <summary><c>GET /api/rooms/{id}/takes</c>: lists the room's photos to choose from.</summary>
    /// <param name="id">The room's id.</param>
    /// <param name="getTakes">The use case.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>200 with the photos, or 404.</returns>
    private static async Task<Results<Ok<List<PhotoTakeResponse>>, NotFound>> GetTakesAsync(Guid id, GetRoomTakes getTakes, CancellationToken cancellationToken)
    {
        var takes = await getTakes.HandleAsync(id, cancellationToken);

        return takes is null ? TypedResults.NotFound() : TypedResults.Ok(takes.Select(PhotoTakeResponse.From).ToList());
    }

    /// <summary><c>GET /api/rooms/{id}/takes/{takeId}/photo</c>: streams one of the room's photos to choose from.</summary>
    /// <param name="id">The room's id.</param>
    /// <param name="takeId">The photo's id.</param>
    /// <param name="getTakes">The use case that lists the photos.</param>
    /// <param name="storage">Where the photos are stored.</param>
    /// <param name="response">Used to set the caching headers.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>200 with the JPEG, or 404 when the room or the photo is missing.</returns>
    private static async Task<Results<FileStreamHttpResult, NotFound>> GetTakePhotoAsync(
        Guid id, Guid takeId, GetRoomTakes getTakes, IFileStorage storage, HttpResponse response, CancellationToken cancellationToken)
    {
        var takes = await getTakes.HandleAsync(id, cancellationToken);
        var take = takes?.FirstOrDefault(t => t.Id == takeId);

        return take is null ? TypedResults.NotFound() : await ImmutableFiles.StreamAsync(take.Key, storage, response, cancellationToken);
    }

    /// <summary><c>POST /api/rooms/{id}/takes/{takeId}/change</c>: has the AI make a changed version of a photo.</summary>
    /// <param name="id">The room's id.</param>
    /// <param name="takeId">The photo to change.</param>
    /// <param name="request">The change, in the user's words.</param>
    /// <param name="changeTake">The use case.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>201 with the new photo, 400 when it couldn't be made, or 404.</returns>
    private static async Task<Results<Created<PhotoTakeResponse>, ProblemHttpResult, NotFound>> ChangeTakeAsync(
        Guid id, Guid takeId, ChangeTakeRequest request, ChangeRoomTake changeTake, CancellationToken cancellationToken)
    {
        var outcome = await changeTake.HandleAsync(id, takeId, request.Instructions, cancellationToken);

        return ToCreatedTake(id, outcome, Constants.Titles.ChangeFailed);
    }

    /// <summary><c>POST /api/rooms/{id}/redesign</c>: has the AI redesign the room's photo.</summary>
    /// <param name="id">The room's id.</param>
    /// <param name="request">What to change.</param>
    /// <param name="redesign">The use case.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>201 with the new photo, 400 when it couldn't be made, or 404.</returns>
    private static async Task<Results<Created<PhotoTakeResponse>, ProblemHttpResult, NotFound>> RedesignAsync(
        Guid id, RedesignRequest request, RedesignRoom redesign, CancellationToken cancellationToken)
    {
        var outcome = await redesign.HandleAsync(id, request.TakeId, request.RoomType, request.Areas, request.Style,
            request.Palette, request.Instructions, request.Note, cancellationToken);

        return ToCreatedTake(id, outcome, Constants.Titles.RedesignFailed);
    }

    /// <summary><c>GET /api/rooms/{id}/panorama</c>: streams the room's 360-degree photo.</summary>
    /// <param name="id">The room's id.</param>
    /// <param name="getRoom">The use case that loads the room.</param>
    /// <param name="storage">Where the photos are stored.</param>
    /// <param name="response">Used to set the caching headers.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>200 with the JPEG, or 404 when the room or its 360-degree photo is missing.</returns>
    private static async Task<Results<FileStreamHttpResult, NotFound>> GetPanoramaAsync(
        Guid id, GetRoom getRoom, IFileStorage storage, HttpResponse response, CancellationToken cancellationToken)
    {
        var room = await getRoom.HandleAsync(id, cancellationToken);

        return room?.Panorama is { } panorama ? await ImmutableFiles.StreamAsync(panorama.Key, storage, response, cancellationToken) : TypedResults.NotFound();
    }

    /// <summary><c>POST /api/rooms/{id}/panorama/views</c>: saves a view of the room's 360-degree photo as one of its photos.</summary>
    /// <param name="id">The room's id.</param>
    /// <param name="request">Which way the view looks, and its lens.</param>
    /// <param name="saveView">The use case.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>201 with the new photo, 400 when the room has no 360-degree photo or the view is out of range, or 404.</returns>
    private static async Task<Results<Created<PhotoTakeResponse>, ProblemHttpResult, NotFound>> SavePanoramaViewAsync(
        Guid id, PanoramaViewRequest request, SaveRoomPanoramaView saveView, CancellationToken cancellationToken)
    {
        var outcome = await saveView.HandleAsync(id, request.ToView(), cancellationToken);

        return ToCreatedTake(id, outcome, Constants.Titles.PanoramaViewFailed);
    }

    /// <summary>A use case's new photo of a room as the endpoint's result.</summary>
    /// <param name="roomId">The room.</param>
    /// <param name="outcome">The photo, a failure the user can read, or <c>null</c> when the user has no such room.</param>
    /// <param name="title">The problem's title when it failed.</param>
    /// <returns>201 with the photo, 400 with why it failed, or 404.</returns>
    private static Results<Created<PhotoTakeResponse>, ProblemHttpResult, NotFound> ToCreatedTake(Guid roomId, Result<PhotoTake>? outcome, string title)
    {
        if (outcome is null)
        {
            return TypedResults.NotFound();
        }

        return outcome.Succeeded
            ? TypedResults.Created(Constants.Routes.TakePhotoUrl(roomId, outcome.Value.Id), PhotoTakeResponse.From(outcome.Value))
            : Problems.BadRequest(outcome.Error, title);
    }

    /// <summary><c>PUT /api/rooms/{id}/takes/{takeId}/note</c>: writes a photo's description.</summary>
    /// <param name="id">The room's id.</param>
    /// <param name="takeId">The photo.</param>
    /// <param name="request">The description.</param>
    /// <param name="describeTake">The use case.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>200 with the photo, 400 when the description is too long, or 404.</returns>
    private static async Task<Results<Ok<PhotoTakeResponse>, NotFound>> DescribeTakeAsync(
        Guid id, Guid takeId, DescribeTakeRequest request, DescribeRoomTake describeTake, CancellationToken cancellationToken)
    {
        var take = await describeTake.HandleAsync(id, takeId, request.Note, cancellationToken);

        return take is null ? TypedResults.NotFound() : TypedResults.Ok(PhotoTakeResponse.From(take));
    }

    /// <summary><c>POST /api/rooms/{id}/takes/{takeId}/choose</c>: makes a photo the room's photo.</summary>
    /// <param name="id">The room's id.</param>
    /// <param name="takeId">The photo.</param>
    /// <param name="chooseTake">The use case.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>200 with the room, 400 when the photo isn't one of its photos, or 404.</returns>
    private static async Task<Results<Ok<RoomResponse>, ProblemHttpResult, NotFound>> ChooseTakeAsync(
        Guid id, Guid takeId, ChooseRoomTake chooseTake, CancellationToken cancellationToken)
    {
        var outcome = await chooseTake.HandleAsync(id, takeId, cancellationToken);

        return ToResponse(outcome, Constants.Titles.ChooseFailed);
    }

    /// <summary><c>DELETE /api/rooms/{id}/takes/{takeId}</c>: deletes one of the room's photos.</summary>
    /// <param name="id">The room's id.</param>
    /// <param name="takeId">The photo.</param>
    /// <param name="deleteTake">The use case.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>200 with the room, 400 for its last photo, or 404.</returns>
    private static async Task<Results<Ok<RoomResponse>, ProblemHttpResult, NotFound>> DeleteTakeAsync(
        Guid id, Guid takeId, DeleteRoomTake deleteTake, CancellationToken cancellationToken)
    {
        var outcome = await deleteTake.HandleAsync(id, takeId, cancellationToken);

        return ToResponse(outcome, Constants.Titles.DeleteTakeFailed);
    }

    /// <summary><c>POST /api/rooms/{id}/plan-design</c>: puts a room of a plan's photos into the plan's design.</summary>
    /// <param name="id">The room's id.</param>
    /// <param name="saveToPlanDesign">The use case.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>200 with the design's id, 400 when the room has no plan or the design is full, or 404.</returns>
    private static async Task<Results<Ok<PlanDesignResponse>, ProblemHttpResult, NotFound>> SaveToPlanDesignAsync(
        Guid id, SaveRoomToPlanDesign saveToPlanDesign, CancellationToken cancellationToken)
    {
        var outcome = await saveToPlanDesign.HandleAsync(id, cancellationToken);

        if (outcome is null)
        {
            return TypedResults.NotFound();
        }

        return outcome.Succeeded
            ? TypedResults.Ok(new PlanDesignResponse(outcome.Value))
            : Problems.BadRequest(outcome.Error, Constants.Titles.PlanDesignFailed);
    }

    /// <summary>Turns a use case's outcome into a response.</summary>
    /// <param name="result">The outcome; <c>null</c> when the room wasn't found.</param>
    /// <param name="title">The problem title for a refusal.</param>
    private static Results<Ok<RoomResponse>, ProblemHttpResult, NotFound> ToResponse(Result<Room>? result, string title)
    {
        if (result is null)
        {
            return TypedResults.NotFound();
        }

        return result.Succeeded
            ? TypedResults.Ok(RoomResponse.From(result.Value))
            : Problems.BadRequest(result.Error, title);
    }
}
