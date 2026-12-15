using static DesignApp.Domain.Constants;

namespace DesignApp.Api.Requests;

/// <summary>Body of <c>PUT /api/blog/votes/{slug}</c>.</summary>
/// <param name="Vote"><c>Like</c>, <c>Dislike</c>, or <c>None</c> to take the vote back.</param>
internal sealed record VoteBlogPostRequest(Vote Vote);
