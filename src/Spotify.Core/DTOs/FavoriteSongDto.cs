namespace Spotify.Core.DTOs;

public class FavoriteSongDto
{
    public Guid UserId { get; set; }
    public int SongId { get; set; }

    public DateTimeOffset LikedAtUtc { get; set; }
}
