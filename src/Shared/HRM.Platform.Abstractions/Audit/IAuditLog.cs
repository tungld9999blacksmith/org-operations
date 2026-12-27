namespace HRM.Platform.Abstractions.Audit;

/// <summary>
/// Append-only audit (BR-COM-03, NFR-AUD-01). Only adds the row; the use case's UnitOfWork commits it with the business data.
/// Never pass document values, national ID or account numbers in <c>detail</c>: field keys and ids only.
/// </summary>
public interface IAuditLog
{
    void Add(string action, string entityType, long? entityId, string? detail = null, bool onBehalf = false);
}
