using System.Diagnostics;
using System.Text.RegularExpressions;
using HRM.Platform.Infrastructure.Observability;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace HRM.Platform.Infrastructure.Http;

/// <summary>
/// Attaches X-Correlation-Id to each request. Does not generate one if the framework already has it: ASP.NET Core creates an Activity with a TraceId
/// (W3C traceparent) and OpenTelemetry export it; this middleware only adds the header and puts the id into the log scope.
/// Headers from the client are validated (length and characters) before being trusted.
/// </summary>
internal sealed partial class CorrelationIdMiddleware(
    RequestDelegate next,
    CorrelationIdAccessor accessor,
    ILogger<CorrelationIdMiddleware> logger)
{
    public const string HeaderName = "X-Correlation-Id";

    public async Task InvokeAsync(HttpContext context)
    {
        var incoming = context.Request.Headers[HeaderName].FirstOrDefault();
        var correlationId = IsValid(incoming)
            ? incoming!
            : Activity.Current?.TraceId.ToString() ?? Guid.NewGuid().ToString("N");

        Activity.Current?.SetTag("hrm.correlation_id", correlationId);
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[HeaderName] = correlationId;
            return Task.CompletedTask;
        });

        using var restore = accessor.Use(correlationId);
        using var scope = logger.BeginScope(new Dictionary<string, object> { ["correlation_id"] = correlationId });
        await next(context);
    }

    private static bool IsValid(string? value) => !string.IsNullOrEmpty(value) && ValidPattern().IsMatch(value);

    [GeneratedRegex(@"^[A-Za-z0-9_.-]{1,100}$")]
    private static partial Regex ValidPattern();
}

public static class CorrelationIdApplicationBuilderExtensions
{
    /// <summary>Placed near the start of the pipeline, before error handling, so every log and Problem Details carries the id.</summary>
    public static IApplicationBuilder UseHrmCorrelationId(this IApplicationBuilder app) =>
        app.UseMiddleware<CorrelationIdMiddleware>();
}
