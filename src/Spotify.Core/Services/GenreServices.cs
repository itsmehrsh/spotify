using Microsoft.EntityFrameworkCore;
using Spotify.Core.Data;
using Spotify.Core.DTOs;
using Spotify.Core.Entities;
using Spotify.Core.Services.Interfaces;

namespace Spotify.Core.Services;

public class GenreServices(AppDbContext context) : IGenreServices
{
    public async Task<IEnumerable<GenreDto>> GetAll(CancellationToken ct)
        => await context.Genres
            .AsNoTracking()
            .Select(genre => new GenreDto
            {
                Id = genre.Id,
                Name = genre.Name
            })
            .ToListAsync(ct);

    public async Task<GenreDto?> GetById(int id, CancellationToken ct)
        => await context.Genres
            .AsNoTracking()
            .Where(genre => genre.Id == id)
            .Select(genre => new GenreDto
            {
                Id = genre.Id,
                Name = genre.Name
            })
            .FirstOrDefaultAsync(ct);

    public async Task<GenreDto> Create(GenreDto genre, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var entity = new Genre { Name = genre.Name };

        context.Genres.Add(entity);
        await context.SaveChangesAsync(ct);

        return new GenreDto
        {
            Id = entity.Id,
            Name = entity.Name
        };
    }

    public async Task<bool> Update(GenreDto genre, CancellationToken ct)
    {
        var existing = await context.Genres.FindAsync([genre.Id], ct);
        if (existing is null) return false;

        ct.ThrowIfCancellationRequested();
        existing.Name = genre.Name;

        await context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> Delete(int id, CancellationToken ct)
    {
        var existing = await context.Genres.FindAsync([id], ct);
        if (existing is null) return false;

        if (await context.Songs.AnyAsync(song => song.GenreId == id, ct)) return false;

        ct.ThrowIfCancellationRequested();
        context.Genres.Remove(existing);
        await context.SaveChangesAsync(ct);
        return true;
    }  
}
