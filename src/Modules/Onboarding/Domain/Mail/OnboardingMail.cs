namespace HRM.Onboarding.Domain.Mail;

internal enum MailStatus
{
    Queued,
    Sent,
    Failed,
}

/// <summary>An email HR sent for a case (ENT-ONB-003). Created only by a person clicking Send (BR-ONB-10).</summary>
internal sealed class OnboardingMail : AggregateRoot
{
    public const int MaxSubjectLength = 200;
    public const int MaxBodyLength = 20000;

    private OnboardingMail() { }

    public OnboardingMail(
        long caseId, long? templateId, IReadOnlyList<string> to, string subject, string body, bool aiGenerated, long actorId, DateTimeOffset now)
    {
        CaseId = caseId;
        TemplateId = templateId;
        Recipients = to.ToList();
        Subject = subject.Trim();
        Body = body.Trim();
        AiGenerated = aiGenerated;
        Status = MailStatus.Queued;
        SentBy = actorId;
        QueuedAt = now;
    }

    /// <summary>Key used by the outbox event, known before the database assigns the ID.</summary>
    public Guid Key { get; private set; } = Guid.NewGuid();
    public long CaseId { get; private set; }
    public long? TemplateId { get; private set; }
    public List<string> Recipients { get; private set; } = [];

    /// <summary>Recipients already served, so a retry does not send twice to the same person.</summary>
    public int DeliveredCount { get; private set; }
    public string Subject { get; private set; } = string.Empty;
    public string Body { get; private set; } = string.Empty;
    public bool AiGenerated { get; private set; }
    public MailStatus Status { get; private set; }
    public long SentBy { get; private set; }
    public DateTimeOffset QueuedAt { get; private set; }
    public DateTimeOffset? SentAt { get; private set; }

    public void MarkDelivered(DateTimeOffset now)
    {
        DeliveredCount++;
        if (DeliveredCount >= Recipients.Count)
        {
            Status = MailStatus.Sent;
            SentAt = now;
        }

        Version++;
    }

    public void MarkFailed()
    {
        Status = MailStatus.Failed;
        Version++;
    }
}
