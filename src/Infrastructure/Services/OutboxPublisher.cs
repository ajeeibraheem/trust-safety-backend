using Application.Abstractions;

namespace Infrastructure.Services;

public class OutboxPublisher : IOutboxPublisher
{
    public Task PublishPendingAsync(CancellationToken ct)
    {
        // Stub: read Outbox table and publish to Kafka/SNS, then mark PublishedAt.
        return Task.CompletedTask;
    }
}
