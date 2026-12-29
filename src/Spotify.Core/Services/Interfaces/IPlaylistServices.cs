using Spotify.Core.DTOs;

namespace Spotify.Core.Services.Interfaces;

/// <summary>Manages playlists belonging to the owner identified by the caller.</summary>
public interface IPlaylistServices
{
    Task<IEnumerable<PlaylistDto>> GetAll(Guid ownerId, CancellationToken ct);
    Task<PlaylistDto?> GetById(int id, Guid ownerId, CancellationToken ct);

    /// <returns>Null if the owner does not exist.</returns>
    Task<PlaylistDto?> Create(PlaylistDto playlist, Guid ownerId, CancellationToken ct);

    /// <returns>False if the playlist does not belong to the supplied owner or does not exist.</returns>
    Task<bool> Update(PlaylistDto playlist, Guid ownerId, CancellationToken ct);

    /// <returns>False if the playlist does not belong to the supplied owner or does not exist.</returns>
    Task<bool> Delete(int id, Guid ownerId, CancellationToken ct);
}
