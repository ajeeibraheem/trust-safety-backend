using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Workers;

public class Program
{
    public static async Task Main(string[] args)
    {
        var host = Host.CreateDefaultBuilder(args)
            .ConfigureServices((ctx, services) =>
            {
                services.AddDbContext<AppDbContext>(opts =>
                    opts.UseNpgsql(ctx.Configuration.GetConnectionString("Postgres")));
                services.AddHostedService<ImageWorker>();
            })
            .Build();

        await host.RunAsync();
    }
}
