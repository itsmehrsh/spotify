using Microsoft.EntityFrameworkCore;
using Spotify.Core.Data;
using Spotify.Core.DTOs;
using Spotify.Core.Entities;
using Spotify.Core.Services.Interfaces;

namespace Spotify.Core.Services;

public class SongServices(AppDbContext context) : ISongServices
{
    public async Task<IEnumerable<SongDto>> GetAll(CancellationToken ct)
        => await context.Songs
            .AsNoTracking()
            .Select(song => new SongDto
            {
                Id = song.Id,
                Title = song.Title,
                DurationSeconds = song.DurationSeconds,
                AudioPath = song.AudioPath,
                CoverImagePath = song.CoverImagePath,
                Lyrics = song.Lyrics,
                ArtistId = song.ArtistId,
                GenreId = song.GenreId,
                AlbumId = song.AlbumId,
                TrackNumber = song.TrackNumber
            })
            .ToListAsync(ct);

    public async Task<SongDto?> GetById(int id, CancellationToken ct)
        => await context.Songs
            .AsNoTracking()
            .Where(song => song.Id == id)
            .Select(song => new SongDto
            {
                Id = song.Id,
                Title = song.Title,
                DurationSeconds = song.DurationSeconds,
                AudioPath = song.AudioPath,
                CoverImagePath = song.CoverImagePath,
                Lyrics = song.Lyrics,
                ArtistId = song.ArtistId,
                GenreId = song.GenreId,
                AlbumId = song.AlbumId,
                TrackNumber = song.TrackNumber
            })
            .FirstOrDefaultAsync(ct);

    public async Task<SongDto?> Create(SongDto song, CancellationToken ct)
    {
        if (!await context.Artists.AnyAsync(artist => artist.Id == song.ArtistId, ct)) return null;
        if (!await context.Genres.AnyAsync(genre => genre.Id == song.GenreId, ct)) return null;
        if (song.AlbumId is not null &&
            !await context.Albums.AnyAsync(album => album.Id == song.AlbumId, ct)) return null;

        var entity = new Song
        {
            Title = song.Title,
            DurationSeconds = song.DurationSeconds,
            AudioPath = song.AudioPath,
            CoverImagePath = song.CoverImagePath,
            Lyrics = song.Lyrics,
            ArtistId = song.ArtistId,
            GenreId = song.GenreId,
            AlbumId = song.AlbumId,
            TrackNumber = song.TrackNumber
        };

        ct.ThrowIfCancellationRequested();
        context.Songs.Add(entity);
        await context.SaveChangesAsync(ct);

        return new SongDto
        {
            Id = entity.Id,
            Title = entity.Title,
            DurationSeconds = entity.DurationSeconds,
            AudioPath = entity.AudioPath,
            CoverImagePath = entity.CoverImagePath,
            Lyrics = entity.Lyrics,
            ArtistId = entity.ArtistId,
            GenreId = entity.GenreId,
            AlbumId = entity.AlbumId,
            TrackNumber = entity.TrackNumber
        };
    }

    public async Task<bool> Update(SongDto song, CancellationToken ct)
    {
        var existing = await context.Songs.FindAsync([song.Id], ct);
        if (existing is null) return false;

        if (!await context.Artists.AnyAsync(artist => artist.Id == song.ArtistId, ct)) return false;
        if (!await context.Genres.AnyAsync(genre => genre.Id == song.GenreId, ct)) return false;
        if (song.AlbumId is not null &&
            !await context.Albums.AnyAsync(album => album.Id == song.AlbumId, ct)) return false;

        ct.ThrowIfCancellationRequested();
        existing.Title = song.Title;
        existing.DurationSeconds = song.DurationSeconds;
        existing.AudioPath = song.AudioPath;
        existing.CoverImagePath = song.CoverImagePath;
        existing.Lyrics = song.Lyrics;
        existing.ArtistId = song.ArtistId;
        existing.GenreId = song.GenreId;
        existing.AlbumId = song.AlbumId;
        existing.TrackNumber = song.TrackNumber;

        await context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> Delete(int id, CancellationToken ct)
    {
        var existing = await context.Songs.FindAsync([id], ct);
        if (existing is null) return false;

        if (await context.PlaylistSongs.AnyAsync(playlistSong => playlistSong.SongId == id, ct)) return false;
        if (await context.FavoriteSongs.AnyAsync(favorite => favorite.SongId == id, ct)) return false;
        if (await context.ListeningEvents.AnyAsync(listeningEvent => listeningEvent.SongId == id, ct)) return false;
        if (await context.Comments.AnyAsync(comment => comment.SongId == id, ct)) return false;

        ct.ThrowIfCancellationRequested();
        context.Songs.Remove(existing);
        await context.SaveChangesAsync(ct);
        return true;
    }
}
