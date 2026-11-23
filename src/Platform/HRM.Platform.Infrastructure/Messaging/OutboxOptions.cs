namespace HRM.Platform.Infrastructure.Messaging;

/// <summary>Mục "Outbox" trong cấu hình. Giá trị mặc định khớp ADR-026 (đề xuất, có thể cấu hình theo môi trường).</summary>
public sealed class OutboxOptions
{
    public const string SectionName = "Outbox";

    /// <summary>Tắt thì không chạy dispatcher; event vẫn được ghi vào bảng.</summary>
    public bool Enabled { get; init; } = true;

    /// <summary>Khoảng quét định kỳ khi không còn việc (lưới an toàn).</summary>
    public TimeSpan PollInterval { get; init; } = TimeSpan.FromSeconds(2);

    public int BatchSize { get; init; } = 50;

    /// <summary>Thời gian một lần claim được giữ; quá hạn thì dòng được lấy lại (at-least-once).</summary>
    public TimeSpan Lease { get; init; } = TimeSpan.FromMinutes(1);

    /// <summary>Số lần thử tối đa trước khi chuyển sang DEAD.</summary>
    public int MaxAttempts { get; init; } = 8;

    public TimeSpan BaseBackoff { get; init; } = TimeSpan.FromSeconds(5);

    public TimeSpan MaxBackoff { get; init; } = TimeSpan.FromMinutes(30);

    /// <summary>Xoá event SUCCEEDED đã xử lý cách đây lâu hơn khoảng này (ADR-026: 7 ngày).</summary>
    public TimeSpan SucceededRetention { get; init; } = TimeSpan.FromDays(7);

    public TimeSpan CleanupInterval { get; init; } = TimeSpan.FromHours(1);
}
