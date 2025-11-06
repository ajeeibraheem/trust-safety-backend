using Application.Abstractions;
using MediatR;

namespace Application.Queries;

public static class GetPostById
{
    public record Query(Guid Id) : IRequest<Response?>;
    public record Response(Guid Id, string Caption, string? JpegUrl, int CommentCount);

    public class Handler(IPostsReader reader) : IRequestHandler<Query, Response?>
    {
        public async Task<Response?> Handle(Query request, CancellationToken ct)
        {
            var p = await reader.GetByIdAsync(request.Id, ct);
            return p is null ? null : new Response(p.Id, p.Caption, p.JpegUrl, p.CommentCount);
        }
    }
}
