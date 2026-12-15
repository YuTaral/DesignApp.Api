using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using static DesignApp.Domain.Constants;

namespace DesignApp.Infrastructure.Database;

/// <summary>Stores the blog posts users marked as read, and their likes and dislikes, in PostgreSQL.</summary>
/// <param name="db">The database.</param>
internal sealed class BlogRepository(AppDbContext db) : IBlogRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<string>> ReadSlugsAsync(string userId, CancellationToken cancellationToken)
    {
        var slugs = await db.BlogReads.AsNoTracking().Where(r => r.UserId == userId).OrderBy(r => r.Slug).Select(r => r.Slug).ToListAsync(cancellationToken);

        return slugs;
    }

    /// <inheritdoc />
    public async Task SetReadAsync(string userId, string slug, bool read, DateTimeOffset now, CancellationToken cancellationToken)
    {
        if (!read)
        {
            await db.BlogReads.Where(r => r.UserId == userId && r.Slug == slug).ExecuteDeleteAsync(cancellationToken);

            return;
        }

        var marked = await db.BlogReads.AnyAsync(r => r.UserId == userId && r.Slug == slug, cancellationToken);
        var count = await db.BlogReads.CountAsync(r => r.UserId == userId, cancellationToken);

        if (marked || count >= Application.Constants.Blog.MaxReadsPerUser)
        {
            return;
        }

        db.BlogReads.Add(BlogRead.Create(Guid.CreateVersion7(), userId, slug, now));

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // The same post was marked from another tab at the same moment: it is marked, which is what was asked.
        }
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<BlogPostVotes>> VotesAsync(string? userId, CancellationToken cancellationToken)
    {
        var counts = await db.BlogVotes.AsNoTracking()
            .GroupBy(v => v.Slug)
            .Select(g => new { Slug = g.Key, Likes = g.Count(v => v.Value == Vote.Like), Dislikes = g.Count(v => v.Value == Vote.Dislike) })
            .ToListAsync(cancellationToken);
        var mine = userId is null
            ? []
            : await db.BlogVotes.AsNoTracking().Where(v => v.UserId == userId).ToDictionaryAsync(v => v.Slug, v => v.Value, cancellationToken);
        var votes = counts.Select(c => new BlogPostVotes(c.Slug, c.Likes, c.Dislikes, mine.GetValueOrDefault(c.Slug, Vote.None))).OrderBy(v => v.Slug).ToList();

        return votes;
    }

    /// <inheritdoc />
    public async Task<BlogPostVotes> SetVoteAsync(string userId, string slug, Vote vote, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var existing = await db.BlogVotes.SingleOrDefaultAsync(v => v.UserId == userId && v.Slug == slug, cancellationToken);
        var count = existing is null && vote != Vote.None ? await db.BlogVotes.CountAsync(v => v.UserId == userId, cancellationToken) : 0;

        if (existing is not null && vote == Vote.None)
        {
            db.BlogVotes.Remove(existing);
        }
        else if (existing is not null)
        {
            existing.Change(vote, now);
        }
        else if (vote != Vote.None && count < Application.Constants.Blog.MaxVotesPerUser)
        {
            db.BlogVotes.Add(BlogVote.Create(Guid.CreateVersion7(now), userId, slug, vote, now));
        }

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // The same vote was cast from another tab at the same moment: the other one stands.
            db.ChangeTracker.Clear();
        }

        var likes = await db.BlogVotes.CountAsync(v => v.Slug == slug && v.Value == Vote.Like, cancellationToken);
        var dislikes = await db.BlogVotes.CountAsync(v => v.Slug == slug && v.Value == Vote.Dislike, cancellationToken);
        var mine = await db.BlogVotes.Where(v => v.UserId == userId && v.Slug == slug).Select(v => v.Value).SingleOrDefaultAsync(cancellationToken);

        return new BlogPostVotes(slug, likes, dislikes, mine);
    }
}
