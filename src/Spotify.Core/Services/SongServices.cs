using Microsoft.AspNetCore.Mvc;
using Spotify.Core.Entities;
using Spotify.Core.Services.Interfaces;

namespace Spotify.Core.Services;

public class SongServices : ISongServices
{
    public Task<IActionResult> CreateSong(Song song)
    {
        throw new NotImplementedException();
    }
}