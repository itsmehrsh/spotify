using Spotify.Core.DTOs;

namespace Spotify.Core.Services.Interfaces;

public interface ISongServices
{
    Task<IEnumerable<SongDto>> GetAll(CancellationToken ct);
    Task<SongDto?> GetById(int id, CancellationToken ct);

    /// <returns>Null if the artist, genre, or supplied album does not exist.</returns>
    Task<SongDto?> Create(SongDto song, CancellationToken ct);

    /// <returns>False if the song, artist, genre, or supplied album does not exist.</returns>
    Task<bool> Update(SongDto song, CancellationToken ct);

    /// <returns>False if the song does not exist or is referenced by other records.</returns>
    Task<bool> Delete(int id, CancellationToken ct);
}
