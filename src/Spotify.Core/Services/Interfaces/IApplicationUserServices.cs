using Microsoft.AspNetCore.Identity;

namespace Spotify.Core.Entities;

public class IApplicationUserServices : IdentityUser<Guid>
{
    // Task<IActionResult> CreateSong(Song song);

}