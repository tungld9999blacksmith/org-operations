using Microsoft.Extensions.Logging;

namespace HRM.Onboarding.Common;

/// <summary>
/// Audit record <c>TEMPLATE_VERSIONED</c> (AC-UC-ONB-01). There is no audit store yet, so the event is written as a
/// structured log entry with a fixed event name (FF-ONB-006-Q3).
/// </summary>
internal static partial class TemplateAudit
{
    public const string TemplateVersioned = "TEMPLATE_VERSIONED";

    [LoggerMessage(EventId = 6001, EventName = TemplateVersioned, Level = LogLevel.Information,
        Message = "TEMPLATE_VERSIONED template {TemplateId} version {VersionNo} effective {EffectiveFrom} by user {ActorId}")]
    public static partial void Versioned(ILogger logger, long templateId, int versionNo, DateOnly effectiveFrom, long actorId);
}
