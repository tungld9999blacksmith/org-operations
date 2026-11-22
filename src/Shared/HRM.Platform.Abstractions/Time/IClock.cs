namespace HRM.Platform.Abstractions.Time;

/// <summary>Đồng hồ máy chủ (NFR-TIME-01). Không dùng DateTime.Now trong Domain hay handler.</summary>
public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
