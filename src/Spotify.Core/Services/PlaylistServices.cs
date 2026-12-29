using Microsoft.EntityFrameworkCore;
using Spotify.Core.Data;
using Spotify.Core.DTOs;
using Spotify.Core.Entities;
using Spotify.Core.Services.Interfaces;

namespace Spotify.Core.Services;

public class PlaylistServices(AppDbContext context) : IPlaylistServices
{
    public async Task<IEnumerable<PlaylistDto>> GetAll(Guid ownerId, CancellationToken ct)
        => await context.Playlists
            .AsNoTracking()
            .Where(playlist => playlist.OwnerId == ownerId)
            .Select(playlist => new PlaylistDto
            {
                Id = playlist.Id,
                Name = playlist.Name,
                Description = playlist.Description,
                OwnerId = playlist.OwnerId,
                CreatedAtUtc = playlist.CreatedAtUtc
            })
            .ToListAsync(ct);

    public async Task<PlaylistDto?> GetById(int id, Guid ownerId, CancellationToken ct)
        => await context.Playlists
            .AsNoTracking()
            .Where(playlist => playlist.Id == id && playlist.OwnerId == ownerId)
            .Select(playlist => new PlaylistDto
            {
                Id = playlist.Id,
                Name = playlist.Name,
                Description = playlist.Description,
                OwnerId = playlist.OwnerId,
                CreatedAtUtc = playlist.CreatedAtUtc
            })
            .FirstOrDefaultAsync(ct);

    public async Task<PlaylistDto?> Create(PlaylistDto playlist, Guid ownerId, CancellationToken ct)
    {
        if (!await context.Users.AnyAsync(user => user.Id == ownerId, ct)) return null;

        var entity = new Playlist
        {
            Name = playlist.Name,
            Description = playlist.Description,
            OwnerId = ownerId
        };

        ct.ThrowIfCancellationRequested();
        context.Playlists.Add(entity);
        await context.SaveChangesAsync(ct);

        return new PlaylistDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            OwnerId = entity.OwnerId,
            CreatedAtUtc = entity.CreatedAtUtc
        };
    }

    public async Task<bool> Update(PlaylistDto playlist, Guid ownerId, CancellationToken ct)
    {
        var existing = await context.Playlists
            .FirstOrDefaultAsync(p => p.Id == playlist.Id && p.OwnerId == ownerId, ct);
        if (existing is null) return false;

        ct.ThrowIfCancellationRequested();
        existing.Name = playlist.Name;
        existing.Description = playlist.Description;

        await context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> Delete(int id, Guid ownerId, CancellationToken ct)
    {
        var existing = await context.Playlists
            .FirstOrDefaultAsync(playlist => playlist.Id == id && playlist.OwnerId == ownerId, ct);
        if (existing is null) return false;

        var playlistSongs = await context.PlaylistSongs
            .Where(playlistSong => playlistSong.PlaylistId == id)
            .ToListAsync(ct);

        ct.ThrowIfCancellationRequested();
        context.PlaylistSongs.RemoveRange(playlistSongs);
        context.Playlists.Remove(existing);
        await context.SaveChangesAsync(ct);
        return true;
    }
}
