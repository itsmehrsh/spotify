using Microsoft.EntityFrameworkCore;
using Spotify.Core.Data;
using Spotify.Core.Entities;
using Spotify.Core.Services.Interfaces;

namespace Spotify.Core.Services;

public class ArtistService(AppDbContext context) : IArtistServices
{
    public async Task<IEnumerable<Artist>> GetAllAsync()
        => await context.Artists.AsNoTracking().ToListAsync();

    public async Task<Artist?> GetByIdAsync(int id)
        => await context.Artists.FindAsync(id);

    public async Task<Artist> CreateAsync(Artist artist)
    {
        context.Artists.Add(artist);
        await context.SaveChangesAsync();
        return artist;
    }

    public async Task<bool> UpdateAsync(Artist artist)
    {
        var existing = await context.Artists.FindAsync(artist.Id);
        if (existing is null) return false;

        existing.Name = artist.Name;
        existing.Biography = artist.Biography;
        existing.ImagePath = artist.ImagePath;

        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await context.Artists.FindAsync(id);
        if (existing is null) return false;

        context.Artists.Remove(existing);
        await context.SaveChangesAsync();
        return true;
    }
}