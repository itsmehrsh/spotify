using Microsoft.EntityFrameworkCore;
using Spotify.Core.Data;
using Spotify.Core.Entities;
using Spotify.Core.Services.Interfaces;

namespace Spotify.Core.Services;

public class ListeningEventService : IListeningEventService
{
    private readonly AppDbContext _context;

    public ListeningEventService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ListeningEvent> CreateAsync(ListeningEvent listeningEvent)
    {
        _context.ListeningEvents.Add(listeningEvent);
        await _context.SaveChangesAsync();
        return listeningEvent;
    }

    public async Task<ListeningEvent?> GetByIdAsync(long id)
        => await _context.ListeningEvents
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<IEnumerable<ListeningEvent>> GetByUserIdAsync(Guid userId, int take = 50)
        => await _context.ListeningEvents
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.StartedAtUtc)
            .Take(take)
            .ToListAsync();

    public async Task<IEnumerable<ListeningEvent>> GetBySongIdAsync(int songId)
        => await _context.ListeningEvents
            .AsNoTracking()
            .Where(x => x.SongId == songId)
            .OrderByDescending(x => x.StartedAtUtc)
            .ToListAsync();

    public async Task<int> GetTotalListenedSecondsAsync(Guid userId)
        => await _context.ListeningEvents
            .Where(x => x.UserId == userId)
            .SumAsync(x => x.ListenedSeconds);

    public async Task<int> GetPlayCountAsync(int songId)
        => await _context.ListeningEvents
            .CountAsync(x => x.SongId == songId);

    public async Task<bool> DeleteAsync(long id)
    {
        var existing = await _context.ListeningEvents.FindAsync(id);
        if (existing is null) return false;

        _context.ListeningEvents.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}