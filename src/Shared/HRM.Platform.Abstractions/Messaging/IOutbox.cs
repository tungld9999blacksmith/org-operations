namespace HRM.Platform.Abstractions.Messaging;

/// <summary>
/// Ghi integration event vào bảng outbox trong transaction hiện tại (ADR-026). Chỉ thêm dòng, không commit:
/// UnitOfWork của use case commit cùng dữ liệu nghiệp vụ.
/// </summary>
public interface IOutbox
{
    /// <param name="dedupKey">Khoá nghiệp vụ tuỳ chọn; trùng khoá sẽ bị từ chối bởi chỉ mục duy nhất.</param>
    void Add(IIntegrationEvent integrationEvent, string? dedupKey = null);
}
