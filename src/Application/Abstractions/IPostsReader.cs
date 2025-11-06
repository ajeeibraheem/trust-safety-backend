using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Abstractions;

public record PostDto(Guid Id, string Caption, string? JpegUrl, int CommentCount, DateTime CreatedAt, List<CommentDto> Last2Comments);
public record CommentDto(Guid Id, Guid PostId, Guid AccountId, string Content, DateTime CreatedAt);

public interface IPostsReader
{
    Task<(string? Next, List<PostDto> Items)> GetPagedAsync(string? cursor, int limit, CancellationToken ct);
    Task<PostDto?> GetByIdAsync(Guid id, CancellationToken ct);
}
