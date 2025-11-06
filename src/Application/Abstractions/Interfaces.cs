namespace Application.Abstractions;

public interface IOutboxPublisher
{
    Task PublishPendingAsync(CancellationToken ct);
}

public interface IImageProcessor
{
    Task<(string path, int width, int height)> ConvertToJpegAsync(string inputPath, int w, int h, CancellationToken ct);
}

public interface IModerationAdapter
{
    Task CheckAsync(string imagePath, CancellationToken ct);
}

public interface IClock { DateTime UtcNow { get; } }
public class UtcClock : IClock { public DateTime UtcNow => DateTime.UtcNow; }
