namespace Spotify.Core.DTOs;

public class AlbumDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateOnly? ReleaseDate { get; set; }
    public string? CoverImagePath { get; set; }

    public int ArtistId { get; set; }
}
