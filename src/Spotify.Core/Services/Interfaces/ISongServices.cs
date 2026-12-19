using Microsoft.AspNetCore.Mvc;
using Spotify.Core.Entities;

namespace Spotify.Core.Services.Interfaces;

public interface ISongServices
{
    Task<IActionResult> CreateSong(Song song);
}