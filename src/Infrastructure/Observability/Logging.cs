using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Observability;

public static class Logging
{
    public static IServiceCollection AddStructuredLogging(this IServiceCollection services) => services;
}
