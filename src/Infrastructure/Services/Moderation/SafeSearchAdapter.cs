using Application.Abstractions;

namespace Infrastructure.Services;

public class SafeSearchAdapter : IModerationAdapter
{
    public Task CheckAsync(string imagePath, CancellationToken ct)
    {
        // Stub: call external SafeSearch-like API (configurable); throw if blocked
        return Task.CompletedTask;
    }
}
