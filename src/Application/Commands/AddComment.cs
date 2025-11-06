using Application.Abstractions;
using Domain.Posts;
using FluentValidation;
using MediatR;

namespace Application.Commands;

public static class AddComment
{
    public record Command(Guid PostId, Guid AccountId, string Content) : IRequest;

    public class Handler(IEventStore store) : IRequestHandler<Command, Unit>
    {
        public async Task<Unit> Handle(Command request, CancellationToken ct)
        {
            var events = await store.LoadAsync(request.PostId, ct);
            var post = EventSourcingHelper.Rehydrate<Post>(events);
            post.AddComment(Guid.NewGuid(), request.AccountId, request.Content);
            await store.AppendAsync(post.Id, post.Version, post.Changes.ToList(), ct);
            post.ClearChanges();
            return Unit.Value;
        }
    }

    public class Validator : AbstractValidator<Command>
    {
        public Validator() => RuleFor(x => x.Content).NotEmpty().MaximumLength(1000);
    }
}

public static class EventSourcingHelper
{
    public static T Rehydrate<T>(IReadOnlyList<Domain.Common.Event> events) where T : Domain.Common.Aggregate, new()
    {
        var agg = new T();
        foreach (var e in events)
        {
            var when = typeof(T).GetMethod("When", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            when!.Invoke(agg, new object[] { e });
        }
        return agg;
    }
}
