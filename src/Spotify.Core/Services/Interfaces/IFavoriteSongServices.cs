using Spotify.Core.Entities;

namespace Spotify.Core.Services.Interfaces;

public interface IFavoriteSongService
{
    Task<bool> AddAsync(Guid userId, int songId);
    Task<bool> RemoveAsync(Guid userId, int songId);
    Task<bool> IsFavoriteAsync(Guid userId, int songId);
    Task<IEnumerable<FavoriteSong>> GetByUserIdAsync(Guid userId);
    Task<int> GetLikesCountAsync(int songId);
}