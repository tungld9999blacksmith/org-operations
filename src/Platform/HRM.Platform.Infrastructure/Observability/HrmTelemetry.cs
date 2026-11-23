using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace HRM.Platform.Infrastructure.Observability;

/// <summary>
/// ActivitySource và Meter của platform. Tên bắt đầu bằng "HRM." nên HRM.ServiceDefaults thu tự động (ADR-020).
/// Không ghi nội dung nghiệp vụ hay dữ liệu cá nhân vào tag.
/// </summary>
public static class HrmTelemetry
{
    public const string SourceName = "HRM.Platform";

    public static readonly ActivitySource Source = new(SourceName);

    private static readonly Meter Meter = new(SourceName);

    public static readonly Counter<long> OutboxDispatched = Meter.CreateCounter<long>("hrm.outbox.dispatched", description: "Số event outbox xử lý thành công");

    public static readonly Counter<long> OutboxFailed = Meter.CreateCounter<long>("hrm.outbox.failed", description: "Số lần xử lý outbox lỗi (sẽ thử lại)");

    public static readonly Counter<long> OutboxDead = Meter.CreateCounter<long>("hrm.outbox.dead", description: "Số event outbox chuyển sang DEAD");

    public static readonly Counter<long> CacheErrors = Meter.CreateCounter<long>("hrm.redis.errors", description: "Lỗi Redis được coi như miss/bỏ qua");
}
