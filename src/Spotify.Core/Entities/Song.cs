namespace Spotify.Core.Entities;

public class Song
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int DurationSeconds { get; set; }

    public string AudioPath { get; set; } = string.Empty;
    public string? CoverImagePath { get; set; }
    public string? Lyrics { get; set; }

    public int ArtistId { get; set; }
    public int GenreId { get; set; }
    public int? AlbumId { get; set; }
    public int? TrackNumber { get; set; }
}