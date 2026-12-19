namespace Spotify.Core.Entities;

public class FavoriteSong
{
    public Guid UserId { get; set; }
    public int SongId { get; set; }

    public DateTimeOffset LikedAtUtc { get; set; }
        = DateTimeOffset.UtcNow;
}