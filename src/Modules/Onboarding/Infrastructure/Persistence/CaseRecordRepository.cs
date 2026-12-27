using HRM.Platform.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HRM.Onboarding.Infrastructure.Persistence;

internal sealed class CaseRecordRepository(HrmDbContext db) : ICaseRecordRepository
{
    private IQueryable<OnboardingDocument> Documents => db.Set<OnboardingDocument>().AsSplitQuery().Include("_fields").Include("_flags");
    private IQueryable<OnboardingSession> Sessions => db.Set<OnboardingSession>().Include("_attendees");

    public void Add(Entity record) => db.Add(record);

    public Task<OnboardingDocument?> FindDocumentAsync(long documentId, CancellationToken cancellationToken) =>
        Documents.FirstOrDefaultAsync(d => d.Id == documentId && d.SupersededAt == null, cancellationToken);

    public Task<OnboardingDocument?> FindDocumentByFileAsync(string fileKey, CancellationToken cancellationToken) =>
        Documents.FirstOrDefaultAsync(d => d.FileKey == fileKey && d.SupersededAt == null, cancellationToken);

    public async Task<IReadOnlyList<OnboardingDocument>> ListDocumentsAsync(
        IReadOnlyCollection<long> caseIds, CancellationToken cancellationToken) =>
        await Documents.Where(d => caseIds.Contains(d.CaseId) && d.SupersededAt == null).OrderBy(d => d.Id).ToListAsync(cancellationToken);

    public async Task<ReviewQueuePage> ListReviewQueueAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        var submitted = db.Set<OnboardingDocument>().Where(d => d.SupersededAt == null && d.Status == DocumentStatus.Submitted);
        var query =
            from c in db.Set<OnboardingCase>()
            join person in db.Set<ProcessPerson>() on c.ProcessPersonId equals person.Id
            join process in db.Set<OnboardingProcess>() on c.ProcessId equals process.Id
            where c.Status != CaseStatus.Closed && c.Status != CaseStatus.Cancelled
            where submitted.Any(d => d.CaseId == c.Id)
            orderby process.StartDate, c.Id
            select new ReviewQueueRow(c.Id, person.FullName, process.StartDate, submitted.Count(d => d.CaseId == c.Id),
                submitted.Where(d => d.CaseId == c.Id).SelectMany(d => EF.Property<List<DocumentFlag>>(d, "_flags")).Count(f => f.ResolvedAt == null));
        return new ReviewQueuePage(
            await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken),
            await query.CountAsync(cancellationToken));
    }

    public Task<bool> HasConsentAsync(long caseId, string policyVersion, CancellationToken cancellationToken) =>
        db.Set<DataConsent>().AnyAsync(c => c.CaseId == caseId && c.PolicyVersion == policyVersion, cancellationToken);

    public Task<DataConsent?> FindConsentAsync(long caseId, string policyVersion, CancellationToken cancellationToken) =>
        db.Set<DataConsent>().FirstOrDefaultAsync(c => c.CaseId == caseId && c.PolicyVersion == policyVersion, cancellationToken);

    public async Task<IReadOnlyList<PolicyAcknowledgement>> ListAcknowledgementsAsync(
        IReadOnlyCollection<long> caseIds, CancellationToken cancellationToken) =>
        await db.Set<PolicyAcknowledgement>().Where(a => caseIds.Contains(a.CaseId)).ToListAsync(cancellationToken);

    public async Task<(IReadOnlyList<TrackMessage> Items, int Total)> ListMessagesAsync(
        long caseId, IReadOnlyCollection<MessageChannel> channels, int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = db.Set<TrackMessage>().AsNoTracking().Where(m => m.CaseId == caseId && channels.Contains(m.Channel));
        var items = await query.OrderByDescending(m => m.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return (items, await query.CountAsync(cancellationToken));
    }

    public async Task<IReadOnlyList<TrackMessage>> ListPinnedAsync(
        long caseId, IReadOnlyCollection<MessageChannel> channels, CancellationToken cancellationToken) =>
        await db.Set<TrackMessage>().AsNoTracking()
            .Where(m => m.CaseId == caseId && m.PinnedAt != null && channels.Contains(m.Channel))
            .OrderByDescending(m => m.PinnedAt)
            .ToListAsync(cancellationToken);

    public Task<TrackMessage?> FindMessageAsync(long caseId, long messageId, CancellationToken cancellationToken) =>
        db.Set<TrackMessage>().FirstOrDefaultAsync(m => m.Id == messageId && m.CaseId == caseId, cancellationToken);

    public Task<OnboardingMail?> FindMailAsync(Guid mailKey, CancellationToken cancellationToken) =>
        db.Set<OnboardingMail>().FirstOrDefaultAsync(m => m.Key == mailKey, cancellationToken);

    public async Task<IReadOnlyDictionary<long, DateTimeOffset>> WelcomeMailDatesAsync(
        IReadOnlyCollection<long> caseIds, CancellationToken cancellationToken) =>
        await db.Set<OnboardingMail>()
            .Where(m => caseIds.Contains(m.CaseId) && m.Status == MailStatus.Sent && m.SentAt != null
                        && (m.TemplateId == null || m.TemplateId == MailTemplates.Welcome))
            .GroupBy(m => m.CaseId)
            .Select(g => new { g.Key, At = g.Min(m => m.SentAt!.Value) })
            .ToDictionaryAsync(g => g.Key, g => g.At, cancellationToken);

    public async Task<IReadOnlyList<IntegrationPlan>> ListPlansAsync(IReadOnlyCollection<long> caseIds, CancellationToken cancellationToken) =>
        await db.Set<IntegrationPlan>().Where(p => caseIds.Contains(p.CaseId)).ToListAsync(cancellationToken);

    public Task<OnboardingSession?> FindSessionAsync(long sessionId, CancellationToken cancellationToken) =>
        Sessions.FirstOrDefaultAsync(s => s.Id == sessionId, cancellationToken);

    public async Task<IReadOnlyList<OnboardingSession>> ListSessionsAsync(IReadOnlyCollection<long> caseIds, CancellationToken cancellationToken) =>
        await Sessions
            .Where(s => EF.Property<List<SessionAttendee>>(s, "_attendees").Any(a => caseIds.Contains(a.CaseId)))
            .OrderBy(s => s.StartAt)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<OnboardingSession>> ListSessionsBetweenAsync(
        DateTimeOffset from, DateTimeOffset to, CancellationToken cancellationToken) =>
        await Sessions.AsNoTracking()
            .Where(s => s.StartAt < to && s.EndAt > from)
            .OrderBy(s => s.StartAt)
            .ToListAsync(cancellationToken);

    public Task<bool> RoomTakenAsync(string room, DateTimeOffset startAt, DateTimeOffset endAt, CancellationToken cancellationToken) =>
        db.Set<OnboardingSession>().AnyAsync(
            s => s.Room != null && s.Room.ToLower() == room.ToLower() && s.StartAt < endAt && s.EndAt > startAt, cancellationToken);
}
