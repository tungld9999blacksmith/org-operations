namespace HRM.Onboarding.Common.Email;

/// <summary>HR chose to email a ticket. One event for each recipient, so a retry never reaches somebody twice.</summary>
internal sealed record TicketEmailRequested(string To, string Subject, string Body, DateTimeOffset OccurredAt) : IIntegrationEvent
{
    public Guid Id { get; init; } = Guid.NewGuid();
}

/// <summary>HR sent a mail to a new hire. The text stays in <c>onb_mail</c>; the event only points to it.</summary>
internal sealed record OnboardingMailQueued(Guid MailKey, DateTimeOffset OccurredAt) : IIntegrationEvent
{
    public Guid Id { get; init; } = Guid.NewGuid();
}
