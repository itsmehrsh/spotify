using Microsoft.AspNetCore.Identity;

namespace Spotify.Core.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public string DisplayName { get; set; } = string.Empty;
    public string? AvatarPath { get; set; }
}