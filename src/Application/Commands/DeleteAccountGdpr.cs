using Application.Abstractions;
using MediatR;

namespace Application.Commands;

public static class DeleteAccountGdpr
{
    public record Command(Guid AccountId) : IRequest;
    public class Handler(IEventStore store) : IRequestHandler<Command, Unit>
    {
        public async Task<Unit> Handle(Command request, CancellationToken ct)
        {
            await store.AppendAsync(request.AccountId, 0, [ new Domain.Posts.AccountDeleted(request.AccountId) ], ct);
            return Unit.Value;
        }
    }
}
