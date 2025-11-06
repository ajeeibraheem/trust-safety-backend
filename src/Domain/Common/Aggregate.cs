namespace Domain.Common;

public abstract record Event
{
    public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
}

public abstract class Aggregate
{
    public Guid Id { get; protected set; }
    public long Version { get; protected set; }
    private readonly List<Event> _changes = new();
    public IReadOnlyList<Event> Changes => _changes;
    protected void ApplyChange(Event e)
    {
        When(e);
        _changes.Add(e);
    }
    protected abstract void When(Event e);
    public void ClearChanges() => _changes.Clear();
}
