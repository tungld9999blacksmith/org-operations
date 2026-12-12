using System.Diagnostics;
using System.Text.Json;
using HRM.Platform.Abstractions.Messaging;
using HRM.Platform.Abstractions.Observability;
using HRM.Platform.Abstractions.Time;
using HRM.Platform.Persistence;
using HRM.Platform.Persistence.Outbox;

namespace HRM.Platform.Infrastructure.Messaging;

/// <summary>Writes the event to <c>shared_outbox_message</c> using the same HrmDbContext as the use case (same transaction, ADR-029).</summary>
internal sealed class EfOutbox(HrmDbContext db, IClock clock, ICorrelationIdAccessor correlation) : IOutbox
{
    public void Add(IIntegrationEvent integrationEvent, string? dedupKey = null)
    {
        var runtimeType = integrationEvent.GetType();
        var payload = JsonSerializer.Serialize(integrationEvent, runtimeType, IntegrationEventJson.Options);

        var message = OutboxMessage.Create(
            eventId: integrationEvent.Id,
            eventType: runtimeType.FullName!,
            schemaVersion: IntegrationEventJson.SchemaVersion,
            payload: payload,
            dedupKey: dedupKey,
            now: clock.UtcNow,
            correlationId: correlation.CorrelationId,
            traceId: Activity.Current?.TraceId.ToString());

        db.Set<OutboxMessage>().Add(message);
    }
}
