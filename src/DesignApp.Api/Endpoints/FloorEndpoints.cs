using DesignApp.Api.Helpers;
using DesignApp.Api.Requests;
using DesignApp.Api.Responses;
using DesignApp.Application.Objects;
using DesignApp.Application.UseCases;
using DesignApp.Domain.Entities;
using Microsoft.AspNetCore.Http.HttpResults;

namespace DesignApp.Api.Endpoints;

/// <summary>
/// The <c>/api/floors</c> endpoints. A floor of a design arranges its built rooms side by side; floors need an account,
/// as designs do.
/// </summary>
internal static class FloorEndpoints
{
    /// <summary>Maps the floor endpoints under <c>/floors</c>.</summary>
    /// <param name="api">The <c>/api</c> route group.</param>
    /// <returns>The same group, for chaining.</returns>
    public static RouteGroupBuilder MapFloorEndpoints(this RouteGroupBuilder api)
    {
        var floors = api.MapGroup(Constants.Routes.Floors).WithTags(Constants.OpenApi.FloorsTag).RequireAuthorization();

        floors.MapGet(Constants.Routes.Root, ListAsync)
            .WithName("ListFloors")
            .WithSummary("Lists the account's floors, each with its design and where its rooms are, oldest first.");

        floors.MapPost(Constants.Routes.Root, CreateAsync)
            .WithName("CreateFloor")
            .WithSummary("Creates an empty floor of one of the account's designs.");

        floors.MapPut(Constants.Routes.ById, SaveAsync)
            .WithName("SaveFloor")
            .WithSummary("Saves a floor's name and where each room is (centimetres); rooms left out are taken off.");

        floors.MapPost(Constants.Routes.FloorRooms, AddRoomAsync)
            .WithName("AddFloorRoom")
            .WithSummary("Puts a built room on a floor, to the right of the rooms there. A room is on one floor at most.");

        floors.MapDelete(Constants.Routes.ById, DeleteAsync)
            .WithName("DeleteFloor")
            .WithSummary("Deletes a floor; its rooms stay.");

        return api;
    }

    /// <summary><c>GET /api/floors</c>.</summary>
    /// <param name="getFloors">Reads the floors.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    private static async Task<Ok<List<FloorResponse>>> ListAsync(GetFloors getFloors, CancellationToken cancellationToken)
    {
        var floors = await getFloors.HandleAsync(cancellationToken);

        return TypedResults.Ok(floors.Select(FloorResponse.From).ToList());
    }

    /// <summary><c>POST /api/floors</c>.</summary>
    /// <param name="request">The floor's design and name.</param>
    /// <param name="createFloor">Creates it.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>201 with the floor, or 400 for invalid input.</returns>
    private static async Task<Results<Created<FloorResponse>, ProblemHttpResult>> CreateAsync(
        CreateFloorRequest request, CreateFloor createFloor, CancellationToken cancellationToken)
    {
        var outcome = await createFloor.HandleAsync(request.DesignId, request.Name ?? "", cancellationToken);

        return outcome.Succeeded
            ? TypedResults.Created(Constants.Routes.FloorUrl(outcome.Value.Id), FloorResponse.From(outcome.Value))
            : Problems.BadRequest(outcome.Error, Constants.Titles.FloorRefused);
    }

    /// <summary><c>PUT /api/floors/{id}</c>.</summary>
    /// <param name="id">The floor.</param>
    /// <param name="request">Its name and rooms.</param>
    /// <param name="saveFloor">Saves them.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    private static async Task<Results<Ok<FloorResponse>, ProblemHttpResult, NotFound>> SaveAsync(
        Guid id, SaveFloorRequest request, SaveFloor saveFloor, CancellationToken cancellationToken)
    {
        var rooms = (request.Rooms ?? []).Select(r => new FloorPlace(r.PlanId, r.X, r.Y, r.Turn)).ToList();
        var outcome = await saveFloor.HandleAsync(id, request.Name ?? "", rooms, cancellationToken);

        return ToResponse(outcome);
    }

    /// <summary><c>POST /api/floors/{id}/rooms</c>.</summary>
    /// <param name="id">The floor.</param>
    /// <param name="request">The room.</param>
    /// <param name="addRoom">Adds it.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    private static async Task<Results<Ok<FloorResponse>, ProblemHttpResult, NotFound>> AddRoomAsync(
        Guid id, AddFloorRoomRequest request, AddRoomToFloor addRoom, CancellationToken cancellationToken)
    {
        var outcome = await addRoom.HandleAsync(id, request.PlanId, cancellationToken);

        return ToResponse(outcome);
    }

    /// <summary><c>DELETE /api/floors/{id}</c>.</summary>
    /// <param name="id">The floor.</param>
    /// <param name="deleteFloor">Deletes it.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    private static async Task<Results<NoContent, NotFound>> DeleteAsync(Guid id, DeleteFloor deleteFloor, CancellationToken cancellationToken)
    {
        var deleted = await deleteFloor.HandleAsync(id, cancellationToken);

        return deleted ? TypedResults.NoContent() : TypedResults.NotFound();
    }

    /// <summary>200 with the floor, 400 with why it was refused, or 404 when there is none.</summary>
    /// <param name="outcome">The use case's outcome; <c>null</c> when the floor wasn't found.</param>
    private static Results<Ok<FloorResponse>, ProblemHttpResult, NotFound> ToResponse(Result<Floor>? outcome)
    {
        if (outcome is null)
        {
            return TypedResults.NotFound();
        }

        return outcome.Succeeded
            ? TypedResults.Ok(FloorResponse.From(outcome.Value))
            : Problems.BadRequest(outcome.Error, Constants.Titles.FloorRefused);
    }
}
