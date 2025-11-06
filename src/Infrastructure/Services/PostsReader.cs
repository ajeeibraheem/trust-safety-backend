using Application.Abstractions;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class PostsReader(AppDbContext db) : IPostsReader
{
    public async Task<(string? Next, List<PostDto> Items)> GetPagedAsync(string? cursor, int limit, CancellationToken ct)
    {
        var after = cursor is null ? DateTime.UtcNow.AddYears(10) : DateTime.Parse(cursor);
        var q = db.PostReadModels
            .AsNoTracking()
            .Where(p => p.CreatedAt < after)
            .OrderByDescending(p => p.CommentCount)
            .ThenByDescending(p => p.CreatedAt)
            .Take(limit + 1);

        var rows = await q.ToListAsync(ct);
        var items = rows.Take(limit).Select(p => new PostDto(
            p.PostId, p.Caption, p.JpegUrl, p.CommentCount, p.CreatedAt,
            db.Comments.Where(c => c.PostId == p.PostId)
                .OrderByDescending(c => c.CreatedAt)
                .Take(2)
                .Select(c => new CommentDto(c.CommentId, c.PostId, c.AccountId, c.Content, c.CreatedAt))
                .ToList()
        )).ToList();

        string? next = rows.Count > limit ? rows.Last().CreatedAt.ToString("O") : null;
        return (next, items);
    }

    public async Task<PostDto?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var p = await db.PostReadModels.AsNoTracking().FirstOrDefaultAsync(x => x.PostId == id, ct);
        if (p is null) return null;
        var last2 = await db.Comments.AsNoTracking()
            .Where(c => c.PostId == id)
            .OrderByDescending(c => c.CreatedAt)
            .Take(2)
            .Select(c => new CommentDto(c.CommentId, c.PostId, c.AccountId, c.Content, c.CreatedAt))
            .ToListAsync(ct);
        return new PostDto(p.PostId, p.Caption, p.JpegUrl, p.CommentCount, p.CreatedAt, last2);
    }
}
