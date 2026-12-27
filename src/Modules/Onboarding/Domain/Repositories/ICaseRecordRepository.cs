namespace HRM.Onboarding.Domain.Repositories;

/// <summary>Records that belong to a case but are saved on their own: documents, consent, mail, messages, plan, sessions.</summary>
internal interface ICaseRecordRepository
{
    void Add(Entity record);

    // Documents. Superseded versions are never returned by the lists.
    Task<OnboardingDocument?> FindDocumentAsync(long documentId, CancellationToken cancellationToken);
    Task<OnboardingDocument?> FindDocumentByFileAsync(string fileKey, CancellationToken cancellationToken);
    Task<IReadOnlyList<OnboardingDocument>> ListDocumentsAsync(IReadOnlyCollection<long> caseIds, CancellationToken cancellationToken);
    Task<ReviewQueuePage> ListReviewQueueAsync(int page, int pageSize, CancellationToken cancellationToken);
    Task<bool> HasConsentAsync(long caseId, string policyVersion, CancellationToken cancellationToken);
    Task<DataConsent?> FindConsentAsync(long caseId, string policyVersion, CancellationToken cancellationToken);
    Task<IReadOnlyList<PolicyAcknowledgement>> ListAcknowledgementsAsync(IReadOnlyCollection<long> caseIds, CancellationToken cancellationToken);

    // Tracker
    Task<(IReadOnlyList<TrackMessage> Items, int Total)> ListMessagesAsync(
        long caseId, IReadOnlyCollection<MessageChannel> channels, int page, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyList<TrackMessage>> ListPinnedAsync(long caseId, IReadOnlyCollection<MessageChannel> channels, CancellationToken cancellationToken);
    Task<TrackMessage?> FindMessageAsync(long caseId, long messageId, CancellationToken cancellationToken);

    // Mail
    Task<OnboardingMail?> FindMailAsync(Guid mailKey, CancellationToken cancellationToken);
    Task<IReadOnlyDictionary<long, DateTimeOffset>> WelcomeMailDatesAsync(IReadOnlyCollection<long> caseIds, CancellationToken cancellationToken);

    // Plan and sessions
    Task<IReadOnlyList<IntegrationPlan>> ListPlansAsync(IReadOnlyCollection<long> caseIds, CancellationToken cancellationToken);
    Task<OnboardingSession?> FindSessionAsync(long sessionId, CancellationToken cancellationToken);
    Task<IReadOnlyList<OnboardingSession>> ListSessionsAsync(IReadOnlyCollection<long> caseIds, CancellationToken cancellationToken);
    Task<IReadOnlyList<OnboardingSession>> ListSessionsBetweenAsync(DateTimeOffset from, DateTimeOffset to, CancellationToken cancellationToken);
    Task<bool> RoomTakenAsync(string room, DateTimeOffset startAt, DateTimeOffset endAt, CancellationToken cancellationToken);
}

internal sealed record ReviewQueueRow(long CaseId, string Name, DateOnly StartDate, int Pending, int Flags);

internal sealed record ReviewQueuePage(IReadOnlyList<ReviewQueueRow> Items, int Total);
