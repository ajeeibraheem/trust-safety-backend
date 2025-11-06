using Application.Abstractions;
using Domain.Posts;
using FluentValidation;
using MediatR;

namespace Application.Commands;

public static class CreatePost
{
    public record Command(Guid AccountId, string Caption, string OriginalPath) : IRequest<Guid>;

    public class Handler(IEventStore store) : IRequestHandler<Command, Guid>
    {
        public async Task<Guid> Handle(Command request, CancellationToken ct)
        {
            var id = Guid.NewGuid();
            var post = Post.Create(id, request.AccountId, request.Caption, request.OriginalPath);
            await store.AppendAsync(id, 0, post.Changes.ToList(), ct);
            post.ClearChanges();
            return id;
        }
    }

    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.Caption).NotEmpty().MaximumLength(300);
        }
    }
}
