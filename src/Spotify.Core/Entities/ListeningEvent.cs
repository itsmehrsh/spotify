namespace Spotify.Core.Entities;

public class ListeningEvent
{
    public long Id { get; set; }

    public Guid UserId { get; set; }
    public int SongId { get; set; }

    public DateTimeOffset StartedAtUtc { get; set; }
    public int ListenedSeconds { get; set; }
}