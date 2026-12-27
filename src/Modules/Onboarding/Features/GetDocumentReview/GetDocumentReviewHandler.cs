namespace HRM.Onboarding.Features.GetDocumentReview;

internal sealed class GetDocumentReviewHandler(
    CaseAccess access, ICaseRecordRepository records, NameBookFactory names, IAuditLog audit, IUnitOfWork unitOfWork, ICurrentUser user)
    : IRequestHandler<GetDocumentReviewQuery, Result<DocumentReviewResponse>>
{
    public async Task<Result<DocumentReviewResponse>> Handle(GetDocumentReviewQuery request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanView(user))
        {
            return Fail.Denied<DocumentReviewResponse>("Only HR can view the documents of a case.");
        }

        var context = await access.LoadAsync(request.CaseId, cancellationToken);
        if (context.IsFailure)
        {
            return OnboardingErrors.Forward<DocumentReviewResponse>(context);
        }

        var (process, onboardingCase, person, _) = context.Value;
        var documents = await records.ListDocumentsAsync([onboardingCase.Id], cancellationToken);
        var book = await names.ForAsync([process], documents.SelectMany(d => d.Fields).Select(f => f.ConfirmedBy), cancellationToken);
        audit.Add("DOCUMENTS_VIEWED", "case", onboardingCase.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<DocumentReviewResponse>.Success(new DocumentReviewResponse(
            onboardingCase.Id, ProcessMapper.ToPerson(process, person, book), documents.Select(d => DocumentMapper.ForReview(d, book)).ToList()));
    }
}
