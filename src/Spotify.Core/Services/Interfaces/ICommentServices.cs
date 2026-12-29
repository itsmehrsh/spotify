using Spotify.Core.DTOs;

namespace Spotify.Core.Services.Interfaces;

public interface ICommentServices
{
    Task<IEnumerable<CommentDto>> GetAll(CancellationToken ct);
    Task<CommentDto?> GetById(int id, CancellationToken ct);

    /// <returns>Null if the author or target does not exist, or if the target is invalid.</returns>
    Task<CommentDto?> Create(CommentDto comment, Guid authorId, CancellationToken ct);

    /// <returns>False if the comment does not exist or belongs to another author.</returns>
    Task<bool> Update(CommentDto comment, Guid authorId, CancellationToken ct);

    /// <returns>False if the comment does not exist or belongs to another author.</returns>
    Task<bool> Delete(int id, Guid authorId, CancellationToken ct);
}
