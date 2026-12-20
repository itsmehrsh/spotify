using Spotify.Core.Entities;

namespace Spotify.Core.Services.Interfaces;

public interface IListeningEventService
{
    Task<ListeningEvent> CreateAsync(ListeningEvent listeningEvent);
    Task<ListeningEvent?> GetByIdAsync(long id);
    Task<IEnumerable<ListeningEvent>> GetByUserIdAsync(Guid userId, int take = 50);
    Task<IEnumerable<ListeningEvent>> GetBySongIdAsync(int songId);
    Task<int> GetTotalListenedSecondsAsync(Guid userId);
    Task<int> GetPlayCountAsync(int songId);
    Task<bool> DeleteAsync(long id);
}