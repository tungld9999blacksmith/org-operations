using HRM.Notifications.Interfaces;

namespace HRM.Offboarding.Features.IssueOffboardingDocument;

internal sealed class IssueOffboardingDocumentHandler(
    CaseScope scope, IRecordRepository records, INotifier notifier, IAuditLog audit, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock)
    : IRequestHandler<IssueOffboardingDocumentCommand, Result<OffboardingDocumentResponse>>
{
    private static readonly string[] Roles = [OffboardingRoles.OfbHr];

    public async Task<Result<OffboardingDocumentResponse>> Handle(IssueOffboardingDocumentCommand request, CancellationToken cancellationToken)
    {
        if (!scope.IsHr)
        {
            return Fail.Denied<OffboardingDocumentResponse>("Only HR can issue a document.");
        }

        var document = await records.FindAsync<OffboardingDocument>(request.DocumentId, cancellationToken);
        var loaded = document is null ? null : await scope.LoadLeaverAsync(document.LeaverId, Roles, (v, _) => v.IsHr, cancellationToken);
        if (document is null || loaded!.IsFailure)
        {
            return Fail.NotFound<OffboardingDocumentResponse>("Document", request.DocumentId);
        }

        var (process, leaver, viewer) = loaded.Value;
        if (viewer.Self?.Id == leaver.Id)
        {
            return Fail.Denied<OffboardingDocumentResponse>("Ask another HR employee to issue your own document.");
        }

        // Also after closing: a former employee may still ask for an employment confirmation.
        if (!process.IsPublished)
        {
            return Fail.Conflict<OffboardingDocumentResponse>("Publish the case before you issue documents.");
        }

        var wasDraft = document.Status == OffboardingDocStatus.Draft;
        var now = clock.UtcNow;
        var issued = document.Issue(request.Body.Body, request.Body.OriginalsReturned == true, user.UserId, now);
        if (issued.IsFailure)
        {
            return Fail.Forward<OffboardingDocumentResponse>(issued);
        }

        if (wasDraft)
        {
            records.Add(LibraryItem.Export(process.Id, ApiNames.Of(document.DocType), $"{ApiNames.Of(document.DocType)} {leaver.FullName}", document.Body,
                null, document.AiGenerated, user.UserId, now));
            notifier.ToUser(leaver.EmployeeId, "DOCUMENT_ISSUED", "A document about your offboarding was issued", Links.LeaverHome);
        }

        audit.Add(wasDraft ? "DOCUMENT_ISSUED" : "ORIGINALS_RETURNED", "offboarding_document", document.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(RecordMapper.ToResponse(document));
    }
}
