using Microsoft.Extensions.Hosting;

namespace Workers;

public class ImageWorker : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            // Placeholder for outbox publishing, image background tasks, etc.
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }
}
