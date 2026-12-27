using HRM.Onboarding.Common.Files;

namespace HRM.Onboarding.Features.GetDocumentFile;

internal sealed class GetDocumentFileHandler(
    CaseAccess access, ICaseRecordRepository records, IFileStorage files, IAuditLog audit, IUnitOfWork unitOfWork, ICurrentUser user)
    : IRequestHandler<GetDocumentFileQuery, Result<StoredFile>>
{
    public async Task<Result<StoredFile>> Handle(GetDocumentFileQuery request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanView(user) && !user.IsInRole(OnboardingRoles.NewHire))
        {
            return Fail.Denied<StoredFile>("Only HR and the new hire can open documents.");
        }

        var document = await records.FindDocumentAsync(request.DocumentId, cancellationToken);
        if (document?.FileKey is null)
        {
            return Fail.NotFound<StoredFile>("Document", request.DocumentId);
        }

        var context = await access.LoadAsync(document.CaseId, cancellationToken);
        // Somebody can hold NEW_HIRE and a staff role: seeing the case as staff does not open its documents.
        if (context.IsFailure || !(context.Value.IsNewHire || OnboardingAccess.CanView(user)))
        {
            return Fail.NotFound<StoredFile>("Document", request.DocumentId);
        }

        audit.Add("DOCUMENT_FILE_VIEWED", "document", document.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<StoredFile>.Success(new StoredFile(
            await files.OpenReadAsync(document.FileKey, cancellationToken), document.ContentType!, document.FileName!));
    }
}
