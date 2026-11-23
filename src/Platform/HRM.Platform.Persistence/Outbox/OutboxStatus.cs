namespace HRM.Platform.Persistence.Outbox;

/// <summary>Giá trị lưu trong cột <c>status</c> (ADR-026). Lưu chuỗi để đọc được trực tiếp trong CSDL.</summary>
public static class OutboxStatus
{
    /// <summary>Chờ phát, hoặc đang lỗi và chờ lần thử kế (xem <c>next_attempt_at</c>).</summary>
    public const string Pending = "PENDING";

    public const string Succeeded = "SUCCEEDED";

    /// <summary>Vượt số lần thử; giữ để điều tra, có thao tác requeue của vận hành.</summary>
    public const string Dead = "DEAD";
}
