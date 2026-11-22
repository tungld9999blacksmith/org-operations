namespace HRM.Platform.Abstractions.Messaging;

/// <summary>Ghi integration event vào bảng outbox trong transaction hiện tại.</summary>
public interface IOutbox
{
    void Add(IIntegrationEvent integrationEvent);
}
