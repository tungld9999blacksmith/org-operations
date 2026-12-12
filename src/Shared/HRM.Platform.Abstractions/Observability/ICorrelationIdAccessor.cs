namespace HRM.Platform.Abstractions.Observability;

/// <summary>
/// Correlation id of the current request (X-Correlation-Id header, defaults to the OpenTelemetry TraceId).
/// Modules read through this interface; they do not read HttpContext directly.
/// </summary>
public interface ICorrelationIdAccessor
{
    /// <summary>The active correlation id, or null when running outside a request/job that has one.</summary>
    string? CorrelationId { get; }
}
