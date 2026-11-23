using System.Diagnostics;
using HRM.Platform.Abstractions.Observability;

namespace HRM.Platform.Infrastructure.Observability;

/// <summary>
/// Mã tương quan theo luồng logic (AsyncLocal). Middleware đặt khi bắt đầu request; dispatcher đặt khi xử lý outbox.
/// Khi không có mã được đặt, dùng TraceId của Activity hiện tại (ASP.NET Core và OpenTelemetry đã có sẵn).
/// </summary>
internal sealed class CorrelationIdAccessor : ICorrelationIdAccessor
{
    private static readonly AsyncLocal<string?> Current = new();

    public string? CorrelationId => Current.Value ?? Activity.Current?.TraceId.ToString();

    /// <summary>Đặt mã cho phạm vi trả về; dispose thì khôi phục mã cũ.</summary>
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
