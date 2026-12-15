using static DesignApp.Domain.Constants;

namespace DesignApp.Application.Objects;

/// <summary>What people think of a blog post.</summary>
/// <param name="Slug">The post's address name.</param>
/// <param name="Likes">How many liked it.</param>
/// <param name="Dislikes">How many disliked it.</param>
/// <param name="Mine">The asking user's own vote; <see cref="Vote.None"/> for a guest or no vote.</param>
public sealed record BlogPostVotes(string Slug, int Likes, int Dislikes, Vote Mine);
