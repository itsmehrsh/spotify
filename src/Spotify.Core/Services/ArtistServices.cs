using Microsoft.EntityFrameworkCore;
using Spotify.Core.Data;
using Spotify.Core.Entities;
using Spotify.Core.Services.Interfaces;

namespace Spotify.Core.Services;

public class ArtistService:IArtistServices
{
        private readonly AppDbContext _context;

        public ArtistService(AppDbContext context)
        {
                _context = context;
        }

        public async Task<IEnumerable<Artist>> GetAllAsync()
                => await _context.Artists.AsNoTracking().ToListAsync();

        public async Task<Artist?> GetByIdAsync(int id)
                => await _context.Artists.FindAsync(id);

        public async Task<Artist> CreateAsync(Artist artist)
        {
                _context.Artists.Add(artist);
                await _context.SaveChangesAsync();
                return artist;
        }

        public async Task<bool> UpdateAsync(Artist artist)
        {
                var existing = await _context.Artists.FindAsync(artist.Id);
                if (existing is null) return false;

                existing.Name = artist.Name;
                existing.Biography = artist.Biography;
                existing.ImagePath = artist.ImagePath;

                await _context.SaveChangesAsync();
                return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
                var existing = await _context.Artists.FindAsync(id);
                if (existing is null) return false;

                _context.Artists.Remove(existing);
                await _context.SaveChangesAsync();
                return true;
        }

}