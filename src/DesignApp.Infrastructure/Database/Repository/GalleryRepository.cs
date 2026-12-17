using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using static DesignApp.Domain.Constants;

namespace DesignApp.Infrastructure.Database;

/// <summary>Reads the public designs and rooms with PostgreSQL: one query over both kinds for the list.</summary>
/// <param name="db">The database.</param>
internal sealed class GalleryRepository(AppDbContext db) : IGalleryRepository
{
    /// <summary>One row of the list, the same shape for a design and a room so the two can be listed together.</summary>
    private sealed class Row
    {
        public GalleryKind Kind { get; init; }
        public Guid Id { get; init; }
        public string Title { get; init; } = "";
        public string Description { get; init; } = "";
        public RoomType? RoomType { get; init; }
        public int Count { get; init; }
        public Guid? CoverRoomId { get; init; }
        public DateTimeOffset PublishedAt { get; init; }
        public int Likes { get; init; }
        public int Dislikes { get; init; }
    }

    /// <inheritdoc />
    public async Task<GalleryPage> SearchAsync(GalleryQuery query, CancellationToken cancellationToken)
    {
        var pattern = query.Search.Length == 0 ? null : $"%{Escape(query.Search)}%";
        var designs = DesignRows(query.RoomType, pattern);
        var rooms = RoomRows(query.RoomType, pattern);
        var rows = query.Kind switch
        {
            GalleryKind.Design => designs,
            GalleryKind.Room => rooms,
            // Rooms first: the union takes its column types from the left side, and only a room has a (text) room type.
            _ => rooms.Union(designs),
        };
        var total = await rows.CountAsync(cancellationToken);
        var ordered = query.Sort switch
        {
            GallerySort.Oldest => rows.OrderBy(r => r.PublishedAt).ThenBy(r => r.Id),
            GallerySort.Title => rows.OrderBy(r => r.Title).ThenBy(r => r.Id),
            GallerySort.MostLiked => rows.OrderByDescending(r => r.Likes - r.Dislikes).ThenByDescending(r => r.Likes).ThenByDescending(r => r.PublishedAt).ThenByDescending(r => r.Id),
            _ => rows.OrderByDescending(r => r.PublishedAt).ThenByDescending(r => r.Id),
        };
        var page = await ordered
            .Skip((query.Page - 1) * Application.Constants.Gallery.PageSize)
            .Take(Application.Constants.Gallery.PageSize)
            .ToListAsync(cancellationToken);
        var coverIds = page.Where(r => r.CoverRoomId is not null).Select(r => r.CoverRoomId!.Value).ToList();
        var sets = await db.Rooms.Where(r => coverIds.Contains(r.Id)).ToDictionaryAsync(r => r.Id, r => r.PhotoSetId, cancellationToken);
        var ids = page.Select(r => r.Id).ToList();
        var mine = query.UserId is null
            ? []
            : await db.GalleryVotes.Where(v => v.UserId == query.UserId && ids.Contains(v.TargetId)).ToDictionaryAsync(v => (v.Kind, v.TargetId), v => v.Value, cancellationToken);
        List<Guid> own = query.UserId is null
            ? []
            : [
                .. await db.Rooms.Where(r => r.OwnerId == query.UserId && ids.Contains(r.Id)).Select(r => r.Id).ToListAsync(cancellationToken),
                .. await db.Designs.Where(d => d.OwnerId == query.UserId && ids.Contains(d.Id)).Select(d => d.Id).ToListAsync(cancellationToken),
            ];
        var items = page
            .Select(r => new GalleryEntry(
                r.Kind, r.Id, r.Title, r.Description, r.RoomType, r.Count, r.CoverRoomId, r.CoverRoomId is { } cover ? sets.GetValueOrDefault(cover) : null, r.PublishedAt,
                new GalleryVotes(r.Likes, r.Dislikes, mine.GetValueOrDefault((r.Kind, r.Id))), own.Contains(r.Id)))
            .ToList();

        return new GalleryPage(items, total, query.Page);
    }

    /// <inheritdoc />
    public async Task<GalleryDesign?> FindDesignAsync(Guid id, CancellationToken cancellationToken)
    {
        var design = await db.Designs.SingleOrDefaultAsync(d => d.Id == id && d.IsPublic, cancellationToken);

        if (design is null)
        {
            return null;
        }

        var ids = design.Rooms.Select(r => r.RoomId).ToList();
        var rooms = await db.Rooms.Where(r => ids.Contains(r.Id)).ToDictionaryAsync(r => r.Id, cancellationToken);
        var found = new List<GalleryRoom>();

        foreach (var designRoom in design.Rooms.OrderBy(r => r.Position))
        {
            if (rooms.TryGetValue(designRoom.RoomId, out var room))
            {
                // A photo with no room plan behind it is named by its place in the design.
                found.Add(await OpenAsync(room, $"{Application.Constants.Gallery.DesignRoomTitle} {found.Count + 1}", cancellationToken));
            }
        }

        return new GalleryDesign(design, found, GalleryVotes.None);
    }

    /// <inheritdoc />
    public async Task<GalleryRoom?> FindRoomAsync(Guid id, CancellationToken cancellationToken)
    {
        var room = await db.Rooms.SingleOrDefaultAsync(
            r => r.Id == id && (r.IsPublic || db.Designs.Any(d => d.IsPublic && d.Rooms.Any(x => x.RoomId == r.Id))), cancellationToken);

        return room is null ? null : await OpenAsync(room, Application.Constants.Gallery.RoomTitle, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<GalleryVotes> VotesAsync(GalleryKind kind, Guid id, string? userId, CancellationToken cancellationToken)
    {
        var votes = db.GalleryVotes.Where(v => v.Kind == kind && v.TargetId == id);
        var likes = await votes.CountAsync(v => v.Value == Vote.Like, cancellationToken);
        var dislikes = await votes.CountAsync(v => v.Value == Vote.Dislike, cancellationToken);
        var mine = userId is null ? Vote.None : await votes.Where(v => v.UserId == userId).Select(v => v.Value).SingleOrDefaultAsync(cancellationToken);

        return new GalleryVotes(likes, dislikes, mine);
    }

    /// <inheritdoc />
    public async Task<GalleryVotes?> SetVoteAsync(GalleryKind kind, Guid id, string userId, Vote vote, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var isPublic = kind == GalleryKind.Design
            ? await db.Designs.AnyAsync(d => d.Id == id && d.IsPublic, cancellationToken)
            : await db.Rooms.AnyAsync(r => r.Id == id && r.IsPublic, cancellationToken);

        if (!isPublic)
        {
            return null;
        }

        var existing = await db.GalleryVotes.SingleOrDefaultAsync(v => v.UserId == userId && v.Kind == kind && v.TargetId == id, cancellationToken);

        if (existing is not null && vote == Vote.None)
        {
            db.GalleryVotes.Remove(existing);
        }
        else if (existing is not null)
        {
            existing.Change(vote, now);
        }
        else if (vote != Vote.None)
        {
            db.GalleryVotes.Add(GalleryVote.Create(Guid.CreateVersion7(now), userId, kind, id, vote, now));
        }

        await db.SaveChangesAsync(cancellationToken);

        return await VotesAsync(kind, id, userId, cancellationToken);
    }

    /// <summary>The public designs, as list rows; the ones with a room of the type, and whose title or description has the text.</summary>
    /// <param name="type">The room type wanted, or <c>null</c>.</param>
    /// <param name="pattern">The <c>ILIKE</c> pattern wanted, or <c>null</c>.</param>
    private IQueryable<Row> DesignRows(RoomType? type, string? pattern)
    {
        var designs = db.Designs.Where(d => d.IsPublic);

        if (type is { } wanted)
        {
            designs = designs.Where(d => d.Rooms.Any(dr => db.Rooms.Any(r => r.Id == dr.RoomId && db.RoomPlans.Any(p => p.Id == r.PlanId && p.RoomType == wanted))));
        }

        if (pattern is not null)
        {
            designs = designs.Where(d => EF.Functions.ILike(d.Name, pattern, "\\") || EF.Functions.ILike(d.Description, pattern, "\\"));
        }

        return designs.Select(d => new Row
        {
            Kind = GalleryKind.Design,
            Id = d.Id,
            Title = d.Name,
            Description = d.Description,
            RoomType = null,
            Count = d.Rooms.Count,
            CoverRoomId = d.Rooms.OrderBy(r => r.Position).Select(r => (Guid?)r.RoomId).FirstOrDefault(),
            PublishedAt = d.PublishedAt ?? d.CreatedAt,
            Likes = db.GalleryVotes.Count(v => v.Kind == GalleryKind.Design && v.TargetId == d.Id && v.Value == Vote.Like),
            Dislikes = db.GalleryVotes.Count(v => v.Kind == GalleryKind.Design && v.TargetId == d.Id && v.Value == Vote.Dislike),
        });
    }

    /// <summary>The public rooms, as list rows; the ones of the type, and whose title has the text.</summary>
    /// <param name="type">The room type wanted, or <c>null</c>.</param>
    /// <param name="pattern">The <c>ILIKE</c> pattern wanted, or <c>null</c>.</param>
    private IQueryable<Row> RoomRows(RoomType? type, string? pattern)
    {
        var rooms = db.Rooms.Where(r => r.IsPublic);

        if (type is { } wanted)
        {
            rooms = rooms.Where(r => db.RoomPlans.Any(p => p.Id == r.PlanId && p.RoomType == wanted));
        }

        var titled = rooms.Select(r => new
        {
            Room = r,
            Title = db.RoomPlans.Where(p => p.Id == r.PlanId).Select(p => p.Name).FirstOrDefault() ?? Application.Constants.Gallery.RoomTitle,
            RoomType = db.RoomPlans.Where(p => p.Id == r.PlanId).Select(p => (RoomType?)p.RoomType).FirstOrDefault(),
        });

        if (pattern is not null)
        {
            titled = titled.Where(t => EF.Functions.ILike(t.Title, pattern, "\\"));
        }

        return titled.Select(t => new Row
        {
            Kind = GalleryKind.Room,
            Id = t.Room.Id,
            Title = t.Title,
            Description = "",
            RoomType = t.RoomType,
            Count = Math.Max(1, db.PhotoTakes.Count(x => x.RoomId == t.Room.Id)),
            CoverRoomId = t.Room.Id,
            PublishedAt = t.Room.PublishedAt ?? t.Room.CreatedAt,
            Likes = db.GalleryVotes.Count(v => v.Kind == GalleryKind.Room && v.TargetId == t.Room.Id && v.Value == Vote.Like),
            Dislikes = db.GalleryVotes.Count(v => v.Kind == GalleryKind.Room && v.TargetId == t.Room.Id && v.Value == Vote.Dislike),
        });
    }

    /// <summary>Adds a room's plan name, type and photos.</summary>
    /// <param name="room">The room.</param>
    /// <param name="untitled">Its name when it has no plan to take one from.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    private async Task<GalleryRoom> OpenAsync(Room room, string untitled, CancellationToken cancellationToken)
    {
        var plan = room.PlanId is { } planId ? await db.RoomPlans.AsNoTracking().SingleOrDefaultAsync(p => p.Id == planId, cancellationToken) : null;
        var takes = await db.PhotoTakes.AsNoTracking().Where(t => t.RoomId == room.Id).OrderBy(t => t.CreatedAt).ThenBy(t => t.Id).ToListAsync(cancellationToken);

        return new GalleryRoom(room, string.IsNullOrWhiteSpace(plan?.Name) ? untitled : plan.Name, plan?.RoomType, takes, Plan: plan);
    }

    /// <summary>Escapes the characters <c>ILIKE</c> treats as wildcards, so a search for "50%" finds "50%".</summary>
    /// <param name="text">The text searched for.</param>
    private static string Escape(string text)
    {
        return text.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
    }
}
