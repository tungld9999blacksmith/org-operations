using System.Net;
using HRM.Platform.Abstractions.Email;

namespace HRM.Offboarding.Common.Email;

/// <summary>HR chose to email a ticket. One event for each recipient, so a retry never reaches somebody twice.</summary>
internal sealed record OffboardingEmailRequested(string To, string Subject, string Body, DateTimeOffset OccurredAt) : IIntegrationEvent
{
    public Guid Id { get; init; } = Guid.NewGuid();
}

internal sealed class OffboardingEmailRequestedHandler(IEmailSender sender) : IIntegrationEventHandler<OffboardingEmailRequested>
{
    /// <summary>HR types plain text: it is encoded, so nothing in it can act as HTML.</summary>
    public Task HandleAsync(OffboardingEmailRequested integrationEvent, CancellationToken cancellationToken) =>
        sender.SendAsync(integrationEvent.To, integrationEvent.Subject,
            WebUtility.HtmlEncode(integrationEvent.Body.ReplaceLineEndings("\n")).Replace("\n", "<br>", StringComparison.Ordinal), cancellationToken);
}
