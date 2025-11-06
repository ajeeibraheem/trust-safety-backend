using MediatR;
using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OpenTelemetry.Metrics;
using Prometheus;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using Api.Middleware;
using Application.Behaviors;
using Application.Abstractions;
using Infrastructure.Persistence;
using Infrastructure.Observability;
using Infrastructure.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, lc) => lc
    .ReadFrom.Configuration(ctx.Configuration)
    .Enrich.FromLogContext());

builder.Services.AddControllers().AddJsonOptions(o =>
{
    o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

// Db
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Postgres")));

// MediatR + pipeline behaviors
builder.Services.AddMediatR(
    typeof(Program).Assembly,
    typeof(Application.Abstractions.IEventStore).Assembly,
    typeof(Application.Commands.CreatePost).Assembly
);
builder.Services.AddMediatR(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(TracingBehavior<,>));

// App services
builder.Services.AddScoped<IClock, UtcClock>();
builder.Services.AddScoped<IEventStore, EventStoreDb>();
builder.Services.AddScoped<IImageProcessor, ImageProcessor>();
builder.Services.AddScoped<IPostsReader, PostsReader>();
builder.Services.AddScoped<IOutboxPublisher, OutboxPublisher>();
builder.Services.AddSingleton<Api.Uploads.ResumableStore>();

builder.Services.AddScoped<IModerationAdapter, SafeSearchAdapter>(); // default; swap to YoloAdapter via DI

// Rate limiting & client heuristics
builder.Services.AddSingleton<ClientHeuristics>();
builder.Services.AddRateLimiter(RateLimitExtensions.BuildFixedPolicy(builder.Configuration));

// OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Social Media API", Version = "v1" });

    // ✅ Avoid schema ID collisions for nested/duplicate type names like "Response"
    c.CustomSchemaIds(t => t.FullName!.Replace('+', '_'));

    // If you had XML docs wired, keep or comment these depending on file presence
    // var xml = Path.Combine(AppContext.BaseDirectory, "Api.xml");
    // if (File.Exists(xml)) c.IncludeXmlComments(xml);
});

// OpenTelemetry
var serviceName = "trust-safety-api";
builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService(serviceName))
    .WithTracing(t => t
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddOtlpExporter())
    .WithMetrics(m => m
        .AddAspNetCoreInstrumentation()
        .AddRuntimeInstrumentation()
        );

var app = builder.Build();

app.UseSerilogRequestLogging();

app.UseRateLimiter();
app.UseMiddleware<TraceLoggingMiddleware>();
app.UseMiddleware<ClientHeuristicsMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.UseHttpMetrics();
app.MapMetrics();

app.Run();

public partial class Program { }
