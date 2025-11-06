using Domain.Common;

namespace Application.Abstractions;

public interface IEventStore
{
    Task AppendAsync(Guid id, long expectedVersion, IReadOnlyList<Event> events, CancellationToken ct);
    Task<IReadOnlyList<Event>> LoadAsync(Guid id, CancellationToken ct);
}
