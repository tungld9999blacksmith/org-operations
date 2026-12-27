using HRM.Onboarding.Common.Documents;
using HRM.Onboarding.Common.Files;
using HRM.Onboarding.Interfaces;
using Microsoft.Extensions.Options;

namespace HRM.Onboarding.Features.UploadDocument;

internal sealed class UploadDocumentHandler(
    CaseAccess access, ICaseRecordRepository records, IFileStorage files, DocumentReader reader, NameBookFactory names,
    IOptions<OnboardingOptions> options, IOutbox outbox, IAuditLog audit, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock)
    : IRequestHandler<UploadDocumentCommand, Result<DocumentResponse>>
{
    public async Task<Result<DocumentResponse>> Handle(UploadDocumentCommand request, CancellationToken cancellationToken)
    {
        var context = await LoadCaseAsync(request.CaseId, cancellationToken);
        if (context.IsFailure)
        {
            return OnboardingErrors.Forward<DocumentResponse>(context);
        }

        var (process, onboardingCase, person, isNewHire) = context.Value;
        if (!onboardingCase.IsActive)
        {
            return Fail.Conflict<DocumentResponse>("The case is closed or being cancelled.", $"case:{onboardingCase.Id}");
        }

        if (!await records.HasConsentAsync(onboardingCase.Id, options.Value.ConsentPolicyVersion, cancellationToken))
        {
            return Fail.Of<DocumentResponse>(ErrorCodes.ConsentRequired,
                "The new hire has to agree to the data processing before documents are uploaded.", "consent");
        }

        if (DocumentCatalog.Find(request.DocType) is not { } type)
        {
            return Fail.Invalid<DocumentResponse>("Select a document type from the list.", "docType");
        }

        if (request.File.Problem(UploadedFile.Scans, "PDF, JPG or PNG") is { } problem)
        {
            return Fail.Invalid<DocumentResponse>(problem, "file");
        }

        var documents = await records.ListDocumentsAsync([onboardingCase.Id], cancellationToken);
        var current = documents.FirstOrDefault(d => d.DocType == type.Code);
        if (current is { Status: DocumentStatus.Submitted } or { IsAccepted: true })
        {
            return Fail.Conflict<DocumentResponse>("This document has been submitted. HR Admin has to request a supplement before it is replaced.", "docType");
        }

        var now = clock.UtcNow;
        var fileKey = await files.SaveAsync(new MemoryStream(request.File.Content), request.File.Name, request.File.ContentType!, cancellationToken);
        try
        {
            var needsOcr = DocumentReader.NeedsOcr(type);
            var document = OnboardingDocument.Upload(onboardingCase.Id, type, fileKey, request.File.Name, request.File.ContentType!,
                ocrPending: needsOcr, onBehalf: !isNewHire, user.UserId, now);
            if (needsOcr && await reader.ReadAsync(document, new MemoryStream(request.File.Content), person.FullName,
                    options.Value.OcrInlineTimeout, cancellationToken) == OcrOutcome.Later)
            {
                outbox.Add(new DocumentOcrRequested(fileKey, now));
            }

            if (!document.OcrPending)
            {
                reader.Check(document, documents.Where(d => d != current), person.FullName, process.StartDate);
            }

            current?.Supersede(now);
            records.Add(document);
            audit.Add("DOCUMENT_UPLOADED", "case", onboardingCase.Id, type.Code, onBehalf: !isNewHire);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Result<DocumentResponse>.Success(isNewHire
                ? DocumentMapper.ForNewHire(document)
                : DocumentMapper.ForReview(document, await names.ForAsync(process, cancellationToken)));
        }
        catch
        {
            // Nothing points to the file: do not keep personal data that nobody can find again.
            await files.DeleteAsync(fileKey, CancellationToken.None);
            throw;
        }
    }

    private async Task<Result<CaseContext>> LoadCaseAsync(long? caseId, CancellationToken cancellationToken)
    {
        if (OnboardingAccess.CanView(user))
        {
            return caseId is { } id
                ? await access.LoadAsync(id, cancellationToken)
                : Fail.Invalid<CaseContext>("Select the case you upload for.", "caseId");
        }

        var own = await access.LoadOwnAsync(cancellationToken);
        return own.IsSuccess && caseId is { } other && other != own.Value.Case.Id ? Fail.NotFound<CaseContext>("Case", other) : own;
    }
}
