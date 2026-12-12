namespace HRM.Platform.Abstractions.Messaging;

/// <summary>
/// Writes the integration event to the outbox table in the current transaction (ADR-026). Only adds the row; does not commit:
/// The use case's UnitOfWork commits together with the business data.
/// </summary>
public interface IOutbox
{
    /// <param name="dedupKey">Optional business key; a duplicate key is rejected by the unique index.</param>
    void Add(IIntegrationEvent integrationEvent, string? dedupKey = null);
}
