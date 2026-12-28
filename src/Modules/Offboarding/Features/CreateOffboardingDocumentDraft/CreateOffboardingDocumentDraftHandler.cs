namespace HRM.Offboarding.Features.CreateOffboardingDocumentDraft;

internal sealed class CreateOffboardingDocumentDraftHandler(
    CaseScope scope, IRecordRepository records, NameBookFactory names, DocumentWriter writer, IAuditLog audit, IUnitOfWork unitOfWork,
    ICurrentUser user, IClock clock)
    : IRequestHandler<CreateOffboardingDocumentDraftCommand, Result<OffboardingDocumentResponse>>
{
    private static readonly string[] Roles = [OffboardingRoles.OfbHr, OffboardingRoles.CbStaff];

    public async Task<Result<OffboardingDocumentResponse>> Handle(
        CreateOffboardingDocumentDraftCommand request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadLeaverAsync(
            request.LeaverId, Roles, (v, l) => v.Self?.Id != l.Id && (v.IsHr || v.IsCb), cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<OffboardingDocumentResponse>(loaded);
        }

        var (process, leaver, _) = loaded.Value;
        if (process.Status == OffboardingStatus.Cancelled)
        {
            return Fail.Conflict<OffboardingDocumentResponse>("The case is cancelled.");
        }

        var type = request.Body.DocType;
        List<(string Title, string? Receiver)> handover = [];
        if (type == OffboardingDocType.HandoverMinutes)
        {
            var accepted = (await records.ListAsync<HandoverItem>([leaver.Id], cancellationToken)).Where(i => i.Status == HandoverStatus.Accepted).ToList();
            var book = await names.ForAsync(accepted.Select(i => (long?)i.ReceiverId), cancellationToken);
            handover = accepted.Select(i => (i.Title, book.Person(i.ReceiverId))).ToList();
        }

        var (body, aiGenerated) = await writer.WriteAsync(process, leaver, type, handover, request.Body.AiDraft == true, cancellationToken);
        var now = clock.UtcNow;
        var document = (await records.ListAsync<OffboardingDocument>([leaver.Id], cancellationToken))
            .FirstOrDefault(d => d.DocType == type && d.Status == OffboardingDocStatus.Draft);
        if (document is null)
        {
            document = new OffboardingDocument(leaver, type, body, aiGenerated, user.UserId, now);
            records.Add(document);
        }
        else
        {
            document.Redraft(body, aiGenerated, user.UserId, now);
        }

        audit.Add("DOCUMENT_DRAFTED", "offboarding_leaver", leaver.Id, ApiNames.Of(type));
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(RecordMapper.ToResponse(document));
    }
}
