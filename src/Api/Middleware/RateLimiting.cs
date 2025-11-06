using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace Api.Middleware;

public static class RateLimitExtensions
{
    public static Action<RateLimiterOptions> BuildFixedPolicy(IConfiguration cfg) => options =>
    {
        var permitLimit = cfg.GetValue("RateLimiting:PermitLimit", 200);
        var window = TimeSpan.FromSeconds(cfg.GetValue("RateLimiting:WindowSeconds", 1));
        options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
        {
            var key = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            return RateLimitPartition.GetFixedWindowLimiter(key, _ => new FixedWindowRateLimiterOptions
            {
                AutoReplenishment = true,
                PermitLimit = permitLimit,
                QueueLimit = 0,
                Window = window
            });
        });
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    };
}
