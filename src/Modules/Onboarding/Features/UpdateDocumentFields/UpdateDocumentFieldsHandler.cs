using HRM.Onboarding.Common.Documents;

namespace HRM.Onboarding.Features.UpdateDocumentFields;

internal sealed class UpdateDocumentFieldsHandler(
    CaseAccess access, ICaseRecordRepository records, DocumentReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateDocumentFieldsCommand, Result<DocumentResponse>>
{
    public async Task<Result<DocumentResponse>> Handle(UpdateDocumentFieldsCommand request, CancellationToken cancellationToken)
    {
        var own = await access.LoadOwnAsync(cancellationToken);
        if (own.IsFailure)
        {
            return OnboardingErrors.Forward<DocumentResponse>(own);
        }

        var (process, onboardingCase, person, _) = own.Value;
        var documents = await records.ListDocumentsAsync([onboardingCase.Id], cancellationToken);
        if (documents.FirstOrDefault(d => d.Id == request.DocumentId) is not { } document)
        {
            return Fail.NotFound<DocumentResponse>("Document", request.DocumentId);
        }

        var updated = document.UpdateFields(request.Fields.Select(f => (f.Key, f.Value)).ToList());
        if (updated.IsFailure)
        {
            return OnboardingErrors.Forward<DocumentResponse>(updated);
        }

        reader.Check(document, documents, person.FullName, process.StartDate);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<DocumentResponse>.Success(DocumentMapper.ForNewHire(document));
    }
}
