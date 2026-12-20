using Microsoft.EntityFrameworkCore;
using Spotify.Core.Data;
using Spotify.Core.Entities;
using Spotify.Core.Services.Interfaces;

namespace Spotify.Core.Services;

public class FavoriteSongService(AppDbContext context) : IFavoriteSongService
{
    public async Task<bool> AddAsync(Guid userId, int songId)
    {
        var exists = await context.FavoriteSongs
            .AnyAsync(x => x.UserId == userId && x.SongId == songId);

        if (exists) return false;

        context.FavoriteSongs.Add(new FavoriteSong
        {
            UserId = userId,
            SongId = songId,
            LikedAtUtc = DateTimeOffset.UtcNow
        });

        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoveAsync(Guid userId, int songId)
    {
        var existing = await context.FavoriteSongs
            .FindAsync(userId, songId);

        if (existing is null) return false;

        context.FavoriteSongs.Remove(existing);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> IsFavoriteAsync(Guid userId, int songId)
        => await context.FavoriteSongs
            .AnyAsync(x => x.UserId == userId && x.SongId == songId);

    public async Task<IEnumerable<FavoriteSong>> GetByUserIdAsync(Guid userId)
        => await context.FavoriteSongs
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.LikedAtUtc)
            .ToListAsync();

    public async Task<int> GetLikesCountAsync(int songId)
        => await context.FavoriteSongs
            .CountAsync(x => x.SongId == songId);
}