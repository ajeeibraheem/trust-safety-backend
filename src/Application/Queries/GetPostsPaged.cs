using Application.Abstractions;
using MediatR;

namespace Application.Queries;

public static class GetPostsPaged
{
    public record Query(string? Cursor, int Limit) : IRequest<Response>;
    public record Response(string? Next, List<Item> Items);
    public record Item(Guid Id, string Caption, string? JpegUrl, int CommentCount, List<Comment> Last2Comments);
    public record Comment(Guid Id, string Content, Guid AccountId, DateTime CreatedAt);

    public class Handler(IPostsReader reader) : IRequestHandler<Query, Response>
    {
        public async Task<Response> Handle(Query request, CancellationToken ct)
        {
            var (next, items) = await reader.GetPagedAsync(request.Cursor, request.Limit, ct);
            var mapped = items.Select(p => new Item(
                p.Id, p.Caption, p.JpegUrl, p.CommentCount,
                p.Last2Comments.Select(c => new Comment(c.Id, c.Content, c.AccountId, c.CreatedAt)).ToList()
            )).ToList();
            return new Response(next, mapped);
        }
    }
}
