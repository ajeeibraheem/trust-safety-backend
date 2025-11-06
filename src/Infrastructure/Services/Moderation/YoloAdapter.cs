using Application.Abstractions;

namespace Infrastructure.Services;

public class YoloAdapter : IModerationAdapter
{
    public Task CheckAsync(string imagePath, CancellationToken ct)
    {
        // Stub: invoke YOLO/ONNX runtime or external service; throw if unsafe.
        return Task.CompletedTask;
    }
}
