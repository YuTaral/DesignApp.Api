namespace DesignApp.Api.Requests;

/// <summary>Body of <c>PUT /api/blog/reads/{slug}</c>.</summary>
/// <param name="Read"><c>true</c> to mark the post as read, <c>false</c> to take the mark back.</param>
internal sealed record SetBlogReadRequest(bool Read);
