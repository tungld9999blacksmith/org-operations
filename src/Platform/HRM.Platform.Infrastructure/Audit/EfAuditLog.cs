using System.Diagnostics;
using HRM.Platform.Abstractions.Audit;
using HRM.Platform.Abstractions.Security;
using HRM.Platform.Abstractions.Time;
using HRM.Platform.Persistence;
using HRM.Platform.Persistence.Audit;

namespace HRM.Platform.Infrastructure.Audit;

/// <summary>Writes to <c>shared_audit_log</c> through the same HrmDbContext as the use case, so both commit together.</summary>
internal sealed class EfAuditLog(HrmDbContext db, ICurrentUser currentUser, IClock clock) : IAuditLog
{
    public void Add(string action, string entityType, long? entityId, string? detail = null, bool onBehalf = false) =>
        db.Set<AuditLogEntry>().Add(new AuditLogEntry(
            clock.UtcNow, currentUser.UserId, action, entityType, entityId, detail, onBehalf, Activity.Current?.TraceId.ToString()));
}
