using Spotify.Core.DTOs;

namespace Spotify.Core.Services.Interfaces;

public interface IGenreServices
{
    Task<IEnumerable<GenreDto>> GetAll(CancellationToken ct);
    Task<GenreDto?> GetById(int id, CancellationToken ct);
    Task<GenreDto> Create(GenreDto genre, CancellationToken ct);
    Task<bool> Update(GenreDto genre, CancellationToken ct);

    /// <returns>False if the genre does not exist or is used by a song.</returns>
    Task<bool> Delete(int id, CancellationToken ct);
}
