using static DesignApp.Domain.Constants;

namespace DesignApp.Api.Requests;

/// <summary>Body of <c>PUT /api/gallery/designs/{id}/vote</c> and <c>PUT /api/gallery/rooms/{id}/vote</c>.</summary>
/// <param name="Vote"><c>Like</c>, <c>Dislike</c>, or <c>None</c> to take the vote back.</param>
internal sealed record SetVoteRequest(Vote Vote);
