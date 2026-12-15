using DesignApp.Api.Helpers;
using DesignApp.Api.Requests;
using DesignApp.Api.Responses;
using DesignApp.Application.Interfaces;
using DesignApp.Application.UseCases;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using static DesignApp.Domain.Constants;

namespace DesignApp.Api.Endpoints;

/// <summary>
/// The <c>/api/gallery</c> endpoints: the designs and rooms their makers made public, open to anyone, with no account.
/// </summary>
internal static class GalleryEndpoints
{
    /// <summary>Maps the gallery endpoints under <c>/gallery</c>.</summary>
    /// <param name="api">The <c>/api</c> route group.</param>
    /// <returns>The same group, for chaining.</returns>
    public static RouteGroupBuilder MapGalleryEndpoints(this RouteGroupBuilder api)
    {
        var gallery = api.MapGroup(Constants.Routes.Gallery).WithTags(Constants.OpenApi.GalleryTag);

        gallery.MapGet(Constants.Routes.Root, BrowseAsync)
            .WithName("BrowseGallery")
            .WithSummary($"Lists the public designs and rooms, {Application.Constants.Gallery.PageSize} to a page.")
            .WithDescription("Optional queries: `q` (text in the title or description), `kind` (`Design` or `Room`), `roomType`, `sort` (`Newest`, `Oldest`, `Title` or `MostLiked`) and `page`.");

        gallery.MapGet(Constants.Routes.GalleryDesign, GetDesignAsync)
            .WithName("GetGalleryDesign")
            .WithSummary("Returns a public design with the photos of its rooms.");

        gallery.MapGet(Constants.Routes.GalleryRoom, GetRoomAsync)
            .WithName("GetGalleryRoom")
            .WithSummary("Returns a room that is public, or in a public design, with its photos.");

        gallery.MapPut(Constants.Routes.GalleryDesignVote, VoteDesignAsync)
            .WithName("VoteGalleryDesign")
            .WithSummary("Likes or dislikes a public design, or takes the user's vote back (`None`). Needs an account.")
            .RequireAuthorization();

        gallery.MapPut(Constants.Routes.GalleryRoomVote, VoteRoomAsync)
            .WithName("VoteGalleryRoom")
            .WithSummary("Likes or dislikes a public room, or takes the user's vote back (`None`). Needs an account.")
            .RequireAuthorization();

        gallery.MapGet(Constants.Routes.GalleryRoomPhoto, GetRoomPhotoAsync)
            .WithName("GetGalleryRoomPhoto")
            .WithSummary("Returns the room's own photo.");

        gallery.MapGet(Constants.Routes.GalleryTakePhoto, GetTakePhotoAsync)
            .WithName("GetGalleryTakePhoto")
            .WithSummary("Returns one of the room's photos.");

        return api;
    }

    /// <summary><c>GET /api/gallery</c>.</summary>
    /// <param name="q">Text the title or description must contain.</param>
    /// <param name="kind">Only designs or only rooms.</param>
    /// <param name="roomType">Only this room type.</param>
    /// <param name="sort">The order; newest first when missing.</param>
    /// <param name="page">The page, from 1.</param>
    /// <param name="browse">The use case.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    private static async Task<Ok<GalleryPageResponse>> BrowseAsync(
        [FromQuery] string? q, [FromQuery] GalleryKind? kind, [FromQuery] RoomType? roomType, [FromQuery] GallerySort? sort, [FromQuery] int? page,
        BrowseGallery browse, CancellationToken cancellationToken)
    {
        var result = await browse.HandleAsync(q, kind, roomType, sort ?? GallerySort.Newest, page ?? 1, cancellationToken);

        return TypedResults.Ok(GalleryPageResponse.From(result));
    }

    /// <summary><c>GET /api/gallery/designs/{id}</c>.</summary>
    /// <param name="id">The design.</param>
    /// <param name="items">The use case.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    private static async Task<Results<Ok<GalleryDesignResponse>, NotFound>> GetDesignAsync(Guid id, GetGalleryItem items, CancellationToken cancellationToken)
    {
        var design = await items.DesignAsync(id, cancellationToken);

        return design is null ? TypedResults.NotFound() : TypedResults.Ok(GalleryDesignResponse.From(design));
    }

    /// <summary><c>GET /api/gallery/rooms/{id}</c>.</summary>
    /// <param name="id">The room.</param>
    /// <param name="items">The use case.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    private static async Task<Results<Ok<GalleryRoomResponse>, NotFound>> GetRoomAsync(Guid id, GetGalleryItem items, CancellationToken cancellationToken)
    {
        var room = await items.RoomAsync(id, cancellationToken);

        return room is null ? TypedResults.NotFound() : TypedResults.Ok(GalleryRoomResponse.From(room));
    }

    /// <summary><c>PUT /api/gallery/designs/{id}/vote</c>.</summary>
    /// <param name="id">The design.</param>
    /// <param name="request">The vote.</param>
    /// <param name="vote">The use case.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    private static async Task<Results<Ok<GalleryVotesResponse>, NotFound>> VoteDesignAsync(Guid id, SetVoteRequest request, VoteGalleryItem vote, CancellationToken cancellationToken)
    {
        var votes = await vote.HandleAsync(GalleryKind.Design, id, request.Vote, cancellationToken);

        return votes is null ? TypedResults.NotFound() : TypedResults.Ok(GalleryVotesResponse.From(votes));
    }

    /// <summary><c>PUT /api/gallery/rooms/{id}/vote</c>.</summary>
    /// <param name="id">The room.</param>
    /// <param name="request">The vote.</param>
    /// <param name="vote">The use case.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    private static async Task<Results<Ok<GalleryVotesResponse>, NotFound>> VoteRoomAsync(Guid id, SetVoteRequest request, VoteGalleryItem vote, CancellationToken cancellationToken)
    {
        var votes = await vote.HandleAsync(GalleryKind.Room, id, request.Vote, cancellationToken);

        return votes is null ? TypedResults.NotFound() : TypedResults.Ok(GalleryVotesResponse.From(votes));
    }

    /// <summary><c>GET /api/gallery/rooms/{id}/photo</c>.</summary>
    /// <param name="id">The room.</param>
    /// <param name="items">The use case.</param>
    /// <param name="storage">Where the photos are stored.</param>
    /// <param name="response">Used to set the caching headers.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    private static async Task<Results<FileStreamHttpResult, NotFound>> GetRoomPhotoAsync(
        Guid id, GetGalleryItem items, IFileStorage storage, HttpResponse response, CancellationToken cancellationToken)
    {
        var key = await items.PhotoKeyAsync(id, null, cancellationToken);

        return key is null ? TypedResults.NotFound() : await ImmutableFiles.StreamAsync(key, storage, response, cancellationToken);
    }

    /// <summary><c>GET /api/gallery/rooms/{id}/takes/{takeId}/photo</c>.</summary>
    /// <param name="id">The room.</param>
    /// <param name="takeId">The photo.</param>
    /// <param name="items">The use case.</param>
    /// <param name="storage">Where the photos are stored.</param>
    /// <param name="response">Used to set the caching headers.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    private static async Task<Results<FileStreamHttpResult, NotFound>> GetTakePhotoAsync(
        Guid id, Guid takeId, GetGalleryItem items, IFileStorage storage, HttpResponse response, CancellationToken cancellationToken)
    {
        var key = await items.PhotoKeyAsync(id, takeId, cancellationToken);

        return key is null ? TypedResults.NotFound() : await ImmutableFiles.StreamAsync(key, storage, response, cancellationToken);
    }
}
