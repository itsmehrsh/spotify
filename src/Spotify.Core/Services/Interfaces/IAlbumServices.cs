using Spotify.Core.Entities;

namespace Spotify.Core.Services.Interfaces;
public interface IAlbumService
{
    Task<IEnumerable<Album>> GetAllAsync(CancellationToken ct);
    Task<Album?> GetByIdAsync(int id, CancellationToken ct);
    Task<IEnumerable<Album>> GetByArtistIdAsync(int artistId, CancellationToken ct);
    Task<Album> CreateAsync(Album album, CancellationToken ct);
    Task<bool> UpdateAsync(Album album, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);

}