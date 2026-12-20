using Spotify.Core.Entities;

namespace Spotify.Core.Services.Interfaces;

public interface IArtistServices
{
    Task<IEnumerable<Artist>> GetAllAsync();
    Task<Artist?> GetByIdAsync(int id);
    Task<Artist> CreateAsync(Artist artist);
    Task<bool> UpdateAsync(Artist artist);
    Task<bool> DeleteAsync(int id);
}