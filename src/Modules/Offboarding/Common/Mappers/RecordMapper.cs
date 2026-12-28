namespace HRM.Offboarding.Common.Mappers;

/// <summary>Records of a leaver → responses.</summary>
internal sealed class RecordMapper(NameBook book, OffboardingSchedule schedule, DateTimeOffset now)
{
    public HandoverItemResponse ToResponse(HandoverItem i) => new(
        i.Id, i.Kind, i.Title, book.Actor(i.ReceiverId, OffboardingRoles.HandoverReceiver)!, i.Details, i.Link, i.Status, i.Question, i.ReturnReason,
        i.RespondedAt, i.DueAt, schedule.StatusOf(i.DueAt, i.CompletedAt, now), i.CompletedAt);

    public HandoverSessionResponse ToResponse(HandoverSession s) => new(
        s.Id, book.Actor(s.ReceiverId, OffboardingRoles.HandoverReceiver)!, s.StartAt, s.EndAt, s.Place, s.Topic, s.StatusAt(now));

    public ReturnItemResponse ToResponse(ReturnItem i, long? ticketId) => new(
        i.Id, i.AssetKind, i.AssetCode, book.Actor(i.AddedManuallyBy), ticketId, i.Status, i.Condition, book.Actor(i.ReceivedBy), i.ReceivedAt,
        i.DueAt, schedule.StatusOf(i.DueAt, i.ReceivedAt, now), i.ReceivedAt);

    public AccessRevocationResponse ToResponse(AccessRevocation a) => new(
        a.Id, a.System, a.Account, a.ScheduledAt, a.DoneAt, book.Actor(a.DoneBy), a.ForwardingUntil, a.ScheduledAt,
        schedule.StatusOf(a.ScheduledAt, a.DoneAt, now), a.DoneAt);

    public ClearanceResponse ToResponse(Clearance c) => new(
        c.Id, book.Department(c.DepartmentId) ?? $"Department {c.DepartmentId}", c.Status, c.Amount, c.Basis, c.Disputed, book.Actor(c.RespondedBy),
        c.DueAt, schedule.StatusOf(c.DueAt, c.RespondedAt, now), c.RespondedAt);

    public static SettlementInputResponse ToResponse(SettlementInput s) => new(
        s.LeaverId, s.LastWorkingDay, s.PaymentDueDate, ToLines(s.Lines.OrderBy(l => l.Id)), s.LockedAt, s.SentAt);

    public static IReadOnlyList<SettlementLineResponse> ToLines(IEnumerable<SettlementLine> lines) =>
        lines.Select(l => new SettlementLineResponse(l.Kind, l.Value, l.Unit, l.Source)).ToList();

    public static OffboardingDocumentResponse ToResponse(OffboardingDocument d) => new(
        d.Id, d.DocType, d.Status, d.AiGenerated, d.Body, d.IssuedAt, d.SignedFileId);

    public OffboardingLibraryItemResponse ToResponse(LibraryItem i) => new(
        i.Id, i.Kind, i.Name, i.DocType, book.Actor(i.CreatedBy)!, i.AiGenerated, i.CreatedAt);

    public static CaseMessageResponse ToResponse(CaseMessage m) => new(
        m.Id, m.Channel, new ActorResponse(m.AuthorId, m.AuthorName, m.AuthorRole), m.Text, m.TaskCode, m.CreatedAt);
}
