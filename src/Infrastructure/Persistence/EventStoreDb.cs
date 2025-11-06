using System.Text.Json;
using Application.Abstractions;
using Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class EventStoreDb(AppDbContext db) : IEventStore
{
    public async Task AppendAsync(Guid id, long expectedVersion, IReadOnlyList<Event> events, CancellationToken ct)
    {
        var current = await db.Events.Where(e => e.AggregateId == id).OrderByDescending(e => e.Version).Select(e => e.Version).FirstOrDefaultAsync(ct);
        if (current != expectedVersion) throw new ConcurrencyException(current, expectedVersion);
        var now = DateTime.UtcNow;

        foreach (var e in events)
        {
            var row = new EventRow
            {
                AggregateId = id,
                Version = ++current,
                Type = e.GetType().FullName!,
                Data = JsonSerializer.Serialize(e, e.GetType()),
                CreatedAt = now
            };
            db.Events.Add(row);
            db.Outbox.Add(new OutboxRow { Topic = "domain-events", Payload = row.Data, CreatedAt = now });
        }
        await db.SaveChangesAsync(ct);
        await ProjectAsync(events, ct);
    }

    public async Task<IReadOnlyList<Event>> LoadAsync(Guid id, CancellationToken ct)
    {
        var rows = await db.Events.Where(e => e.AggregateId == id).OrderBy(e => e.Version).ToListAsync(ct);
        return rows.Select(r => JsonSerializer.Deserialize<Event>(r.Data, new JsonSerializerOptions{Converters = { new EventJsonConverter() }})!).ToList();
    }

    private async Task ProjectAsync(IReadOnlyList<Event> events, CancellationToken ct)
    {
        foreach (var e in events)
        {
            switch (e)
            {
                case Domain.Posts.PostCreated pc:
                    db.PostReadModels.Add(new PostReadModel{ PostId = pc.PostId, Caption = pc.Caption, CreatedAt = DateTime.UtcNow });
                    break;
                case Domain.Posts.ImageProcessed ip:
                    var p = await db.PostReadModels.FindAsync([ip.PostId], ct);
                    if (p != null) p.JpegUrl = ip.JpegPath;
                    break;
                case Domain.Posts.CommentAdded c:
                    db.Comments.Add(new CommentReadModel{ CommentId = c.CommentId, PostId = c.PostId, AccountId = c.AccountId, Content = c.Content, CreatedAt = DateTime.UtcNow });
                    var post = await db.PostReadModels.FindAsync([c.PostId], ct);
                    if (post != null) post.CommentCount += 1;
                    break;
                case Domain.Posts.AccountDeleted ad:
                    // Demo: wipe all read models (in prod, filter by AccountId)
                    db.PostReadModels.RemoveRange(db.PostReadModels);
                    db.Comments.RemoveRange(db.Comments);
                    break;
            }
        }
        await db.SaveChangesAsync(ct);
    }
}

public class ConcurrencyException(long actual, long expected) : Exception($"Concurrency conflict. Actual: {actual}, Expected: {expected}");

public class EventJsonConverter : System.Text.Json.Serialization.JsonConverter<Domain.Common.Event>
{
    public override bool CanConvert(Type typeToConvert) => typeof(Domain.Common.Event).IsAssignableFrom(typeToConvert);
    public override Domain.Common.Event? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        // Fallback: try discriminated union by type guessing isn't ideal.
        // For demo, attempt direct deserialize to known event types.
        var clone = reader; // copy
        using var doc = JsonDocument.ParseValue(ref clone);
        var root = doc.RootElement;
        if (root.TryGetProperty("PostId", out _))
        {
            if (root.TryGetProperty("OriginalPath", out _))
                return JsonSerializer.Deserialize<Domain.Posts.PostCreated>(root.GetRawText())!;
            if (root.TryGetProperty("JpegPath", out _))
                return JsonSerializer.Deserialize<Domain.Posts.ImageProcessed>(root.GetRawText())!;
            if (root.TryGetProperty("CommentId", out _))
                return JsonSerializer.Deserialize<Domain.Posts.CommentAdded>(root.GetRawText())!;
        }
        if (root.TryGetProperty("AccountId", out _))
            return JsonSerializer.Deserialize<Domain.Posts.AccountDeleted>(root.GetRawText())!;
        return JsonSerializer.Deserialize<Domain.Posts.AccountDeleted>(root.GetRawText())!;
    }
    public override void Write(Utf8JsonWriter writer, Domain.Common.Event value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, value, value.GetType(), options);
    }
}
