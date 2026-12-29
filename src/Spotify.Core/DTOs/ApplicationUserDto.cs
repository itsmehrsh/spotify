namespace Spotify.Core.DTOs;

public class ApplicationUserDto
{
    public Guid Id { get; set; }
    public string? UserName { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string? AvatarPath { get; set; }
}
