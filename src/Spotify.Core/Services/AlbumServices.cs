using Microsoft.EntityFrameworkCore;
using Spotify.Core.Data;
using Spotify.Core.Entities;
using Spotify.Core.Services.Interfaces;

namespace Spotify.Core.Services;

public class AlbumService(AppDbContext context) : IAlbumService
{
    public async Task<IEnumerable<Album>> GetAllAsync(CancellationToken ct)
        => await context.Albums.AsNoTracking().ToListAsync(ct);  //Expression-bodied Method

    public async Task<Album?> GetByIdAsync(int id,CancellationToken ct)
        => await context.Albums.FindAsync([id],ct);

    public async Task<IEnumerable<Album>> GetByArtistIdAsync(int artistId,CancellationToken ct)
        => await context.Albums
            .Where(a => a.ArtistId == artistId)
            .AsNoTracking()
            .ToListAsync(ct);

    public async Task<Album> CreateAsync(Album album,CancellationToken ct)
    {
        context.Albums.Add(album);
        await context.SaveChangesAsync(ct);
        return album;
    }

    public async Task<bool> UpdateAsync(Album album,CancellationToken ct)
    {
        var existing = await context.Albums.FindAsync([album.Id],ct);
        if (existing is null) return false;

        existing.Title = album.Title;
        existing.ReleaseDate = album.ReleaseDate;
        existing.CoverImagePath = album.CoverImagePath;
        existing.ArtistId = album.ArtistId;

        await context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteAsync(int id,CancellationToken ct)
    {
        var existing = await context.Albums.FindAsync([id],ct);
        if (existing is null) return false;

        context.Albums.Remove(existing);
        await context.SaveChangesAsync(ct);
        return true;
    }
}