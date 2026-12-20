using Microsoft.EntityFrameworkCore;
using Spotify.Core.Data;
using Spotify.Core.Entities;
using Spotify.Core.Services.Interfaces;

namespace Spotify.Core.Services;

public class AlbumService : IAlbumService
{
    private readonly AppDbContext _context;

    public AlbumService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Album>> GetAllAsync()
        => await _context.Albums.AsNoTracking().ToListAsync();

    public async Task<Album?> GetByIdAsync(int id)
        => await _context.Albums.FindAsync(id);

    public async Task<IEnumerable<Album>> GetByArtistIdAsync(int artistId)
        => await _context.Albums
            .Where(a => a.ArtistId == artistId)
            .AsNoTracking()
            .ToListAsync();

    public async Task<Album> CreateAsync(Album album)
    {
        _context.Albums.Add(album);
        await _context.SaveChangesAsync();
        return album;
    }

    public async Task<bool> UpdateAsync(Album album)
    {
        var existing = await _context.Albums.FindAsync(album.Id);
        if (existing is null) return false;

        existing.Title = album.Title;
        existing.ReleaseDate = album.ReleaseDate;
        existing.CoverImagePath = album.CoverImagePath;
        existing.ArtistId = album.ArtistId;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _context.Albums.FindAsync(id);
        if (existing is null) return false;

        _context.Albums.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}