using Application.Abstractions;
using MediatR;

namespace Application.Commands;

public static class CompleteUpload
{
    public record Command(Guid AccountId, string Caption, string FilePath) : IRequest<Guid>;
    public class Handler(IEventStore store, IImageProcessor img, IModerationAdapter moderation) : IRequestHandler<Command, Guid>
    {
        public async Task<Guid> Handle(Command request, CancellationToken ct)
        {
            await moderation.CheckAsync(request.FilePath, ct);

            var postId = Guid.NewGuid();
            await store.AppendAsync(postId, 0, [ new Domain.Posts.PostCreated(postId, request.AccountId, request.Caption, request.FilePath) ], ct);

            var processed = await img.ConvertToJpegAsync(request.FilePath, 600, 600, ct);
            await store.AppendAsync(postId, 1, [ new Domain.Posts.ImageProcessed(postId, processed.path, processed.width, processed.height) ], ct);
            return postId;
        }
    }
}
