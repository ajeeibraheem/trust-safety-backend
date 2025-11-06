using System.Net;
using Microsoft.Extensions.Primitives;
using OpenTelemetry.Trace;

namespace Api.Middleware;

public class ClientHeuristics
{
    public bool IsSuspicious(HttpContext ctx)
    {
        var ua = ctx.Request.Headers.UserAgent.ToString();
        if (string.IsNullOrWhiteSpace(ua) || ua.Contains("curl") || ua.Contains("bot", StringComparison.OrdinalIgnoreCase))
            return true;
        if (ctx.Connection.RemoteIpAddress is IPAddress ip && (IPAddress.IsLoopback(ip) || ip.Equals(IPAddress.IPv6Loopback)))
            return false;
        return false;
    }
}

public class ClientHeuristicsMiddleware(RequestDelegate next, ClientHeuristics heuristics)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var suspicious = heuristics.IsSuspicious(context);
        if (suspicious)
        {
            context.Response.Headers["X-Client-Heuristic"] = new StringValues("suspicious");
        }
        await next(context);
    }
}

public class TraceLoggingMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.Headers["X-TraceId"] = context.TraceIdentifier;
        await next(context);
    }
}
