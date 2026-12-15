using DesignApp.Api.Requests;
using DesignApp.Api.Responses;
using DesignApp.Application.UseCases;
using Microsoft.AspNetCore.Http.HttpResults;

namespace DesignApp.Api.Endpoints;

/// <summary>The <c>/api/blog</c> endpoints: which posts of the blog the signed-in user has read. The posts themselves are in the web app.</summary>
internal static class BlogEndpoints
{
    /// <summary>Maps the blog endpoints under <c>/blog</c>.</summary>
    /// <param name="api">The <c>/api</c> route group.</param>
    /// <returns>The same group, for chaining.</returns>
    public static RouteGroupBuilder MapBlogEndpoints(this RouteGroupBuilder api)
    {
        var blog = api.MapGroup(Constants.Routes.Blog).WithTags(Constants.OpenApi.BlogTag);

        blog.MapGet(Constants.Routes.BlogReads, ListAsync)
            .WithName("ListBlogReads")
            .WithSummary("Lists the slugs of the posts the user marked as read. Needs an account.")
            .RequireAuthorization();

        blog.MapPut(Constants.Routes.BlogRead, SetAsync)
            .WithName("SetBlogRead")
            .WithSummary("Marks a post as read, or takes the mark back (`read: false`). Marking twice changes nothing. Needs an account.")
            .RequireAuthorization();

        blog.MapGet(Constants.Routes.BlogVotes, ListVotesAsync)
            .WithName("ListBlogVotes")
            .WithSummary("Lists the likes and dislikes of the posts that have votes, with the user's own. Open to anyone.");

        blog.MapPut(Constants.Routes.BlogVote, VoteAsync)
            .WithName("VoteBlogPost")
            .WithSummary("Likes or dislikes a post, or takes the user's vote back (`None`). Needs an account.")
            .RequireAuthorization();

        return api;
    }

    /// <summary><c>GET /api/blog/reads</c>.</summary>
    /// <param name="list">The use case.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    private static async Task<Ok<IReadOnlyList<string>>> ListAsync(ListBlogReads list, CancellationToken cancellationToken)
    {
        var slugs = await list.HandleAsync(cancellationToken);

        return TypedResults.Ok(slugs);
    }

    /// <summary><c>GET /api/blog/votes</c>.</summary>
    /// <param name="list">The use case.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    private static async Task<Ok<IReadOnlyList<BlogPostVotesResponse>>> ListVotesAsync(ListBlogVotes list, CancellationToken cancellationToken)
    {
        var votes = await list.HandleAsync(cancellationToken);
        var response = (IReadOnlyList<BlogPostVotesResponse>)votes.Select(BlogPostVotesResponse.From).ToList();

        return TypedResults.Ok(response);
    }

    /// <summary><c>PUT /api/blog/votes/{slug}</c>.</summary>
    /// <param name="slug">The post's address name.</param>
    /// <param name="request">The vote.</param>
    /// <param name="vote">The use case.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    private static async Task<Results<Ok<BlogPostVotesResponse>, NotFound>> VoteAsync(string slug, VoteBlogPostRequest request, VoteBlogPost vote, CancellationToken cancellationToken)
    {
        var votes = await vote.HandleAsync(slug, request.Vote, cancellationToken);

        return votes is null ? TypedResults.NotFound() : TypedResults.Ok(BlogPostVotesResponse.From(votes));
    }

    /// <summary><c>PUT /api/blog/reads/{slug}</c>.</summary>
    /// <param name="slug">The post's address name.</param>
    /// <param name="request">Read or not.</param>
    /// <param name="set">The use case.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    private static async Task<Results<NoContent, NotFound>> SetAsync(string slug, SetBlogReadRequest request, SetBlogRead set, CancellationToken cancellationToken)
    {
        var stored = await set.HandleAsync(slug, request.Read, cancellationToken);

        return stored ? TypedResults.NoContent() : TypedResults.NotFound();
    }
}
