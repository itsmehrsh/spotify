using Spotify.Core.Entities;

namespace Spotify.Core.Interfaces;
public interface IAlbumServices
{
    Task<IEnumerable<Album>> GetAllAsync();
    Task<Album?> GetByIdAsync(int id);
    Task<IEnumerable<Album>> GetByArtistIdAsync(int artistId);
    Task<Album> CreateAsync(Album album);
    Task<bool> UpdateAsync(Album album);
    Task<bool> DeleteAsync(int id);

}