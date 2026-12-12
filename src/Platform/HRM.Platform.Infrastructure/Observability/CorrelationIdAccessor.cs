using System.Diagnostics;
using HRM.Platform.Abstractions.Observability;

namespace HRM.Platform.Infrastructure.Observability;

/// <summary>
/// Correlation id per logical flow (AsyncLocal). Middleware sets it when a request starts; the dispatcher sets it when processing the outbox.
/// When no id is set, uses the TraceId of the current Activity (already provided by ASP.NET Core and OpenTelemetry).
/// </summary>
internal sealed class CorrelationIdAccessor : ICorrelationIdAccessor
{
    private static readonly AsyncLocal<string?> Current = new();

    public string? CorrelationId => Current.Value ?? Activity.Current?.TraceId.ToString();

    /// <summary>Sets the id for the returned scope; disposing it restores the previous id.</summary>
    public IDisposable Use(string? correlationId)
    {
        var previous = Current.Value;
        Current.Value = correlationId;
        return new Restore(previous);
    }

    private sealed class Restore(string? previous) : IDisposable
    {
        public void Dispose() => Current.Value = previous;
    }
}
