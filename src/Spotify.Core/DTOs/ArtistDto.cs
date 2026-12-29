namespace Spotify.Core.DTOs;

public class ArtistDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Biography { get; set; }
    public string? ImagePath { get; set; }
}
