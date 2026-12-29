using Microsoft.EntityFrameworkCore;
using Spotify.Core.Data;
using Spotify.Core.DTOs;
using Spotify.Core.Entities;
using Spotify.Core.Services.Interfaces;

namespace Spotify.Core.Services;

public class CommentServices(AppDbContext context) : ICommentServices
{
    public async Task<IEnumerable<CommentDto>> GetAll(CancellationToken ct)
        => await context.Comments
            .AsNoTracking()
            .Select(comment => new CommentDto
            {
                Id = comment.Id,
                Content = comment.Content,
                AuthorId = comment.AuthorId,
                SongId = comment.SongId,
                AlbumId = comment.AlbumId,
                CreatedAtUtc = comment.CreatedAtUtc,
                UpdatedAtUtc = comment.UpdatedAtUtc
            })
            .ToListAsync(ct);

    public async Task<CommentDto?> GetById(int id, CancellationToken ct)
        => await context.Comments
            .AsNoTracking()
            .Where(comment => comment.Id == id)
            .Select(comment => new CommentDto
            {
                Id = comment.Id,
                Content = comment.Content,
                AuthorId = comment.AuthorId,
                SongId = comment.SongId,
                AlbumId = comment.AlbumId,
                CreatedAtUtc = comment.CreatedAtUtc,
                UpdatedAtUtc = comment.UpdatedAtUtc
            })
            .FirstOrDefaultAsync(ct);

    public async Task<CommentDto?> Create(CommentDto comment, Guid authorId, CancellationToken ct)
    {
        if (!await context.Users.AnyAsync(user => user.Id == authorId, ct)) return null;

        if ((comment.SongId is null && comment.AlbumId is null) ||
            (comment.SongId is not null && comment.AlbumId is not null)) return null;

        if (comment.SongId is not null &&
            !await context.Songs.AnyAsync(song => song.Id == comment.SongId, ct)) return null;
        if (comment.AlbumId is not null &&
            !await context.Albums.AnyAsync(album => album.Id == comment.AlbumId, ct)) return null;

        var entity = new Comment
        {
            Content = comment.Content,
            AuthorId = authorId,
            SongId = comment.SongId,
            AlbumId = comment.AlbumId
        };

        ct.ThrowIfCancellationRequested();
        context.Comments.Add(entity);
        await context.SaveChangesAsync(ct);

        return new CommentDto
        {
            Id = entity.Id,
            Content = entity.Content,
            AuthorId = entity.AuthorId,
            SongId = entity.SongId,
            AlbumId = entity.AlbumId,
            CreatedAtUtc = entity.CreatedAtUtc,
            UpdatedAtUtc = entity.UpdatedAtUtc
        };
    }

    public async Task<bool> Update(CommentDto comment, Guid authorId, CancellationToken ct)
    {
        var existing = await context.Comments
            .FirstOrDefaultAsync(c => c.Id == comment.Id && c.AuthorId == authorId, ct);
        if (existing is null) return false;

        ct.ThrowIfCancellationRequested();
        existing.Content = comment.Content;
        existing.UpdatedAtUtc = DateTimeOffset.UtcNow;

        await context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> Delete(int id, Guid authorId, CancellationToken ct)
    {
        var existing = await context.Comments
            .FirstOrDefaultAsync(comment => comment.Id == id && comment.AuthorId == authorId, ct);
        if (existing is null) return false;

        ct.ThrowIfCancellationRequested();
        context.Comments.Remove(existing);
        await context.SaveChangesAsync(ct);
        return true;
    }
}
