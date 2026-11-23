using System.Diagnostics;
using System.Text.RegularExpressions;
using HRM.Platform.Infrastructure.Observability;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace HRM.Platform.Infrastructure.Http;

/// <summary>
/// Gắn X-Correlation-Id cho mỗi request. Không tự sinh nếu framework đã có: ASP.NET Core tạo Activity với TraceId
/// (W3C traceparent) và OpenTelemetry xuất nó; middleware này chỉ bổ sung header và đưa mã vào log scope.
/// Header đến từ client được kiểm định (độ dài và ký tự) trước khi tin dùng.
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
    /// <summary>Đặt gần đầu pipeline, trước xử lý lỗi, để mọi log và Problem Details đều có mã.</summary>
    public static IApplicationBuilder UseHrmCorrelationId(this IApplicationBuilder app) =>
        app.UseMiddleware<CorrelationIdMiddleware>();
}
