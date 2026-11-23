namespace HRM.Platform.Abstractions.Observability;

/// <summary>
/// Mã tương quan của request hiện tại (header X-Correlation-Id, mặc định là TraceId của OpenTelemetry).
/// Module đọc qua interface này; không đọc HttpContext trực tiếp.
/// </summary>
public interface ICorrelationIdAccessor
{
    /// <summary>Mã đang hoạt động, hoặc null khi chạy ngoài request/job đã gắn mã.</summary>
    string? CorrelationId { get; }
}
