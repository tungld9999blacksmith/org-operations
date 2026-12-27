using HRM.Onboarding.Common.Documents;

namespace HRM.Onboarding.Features.ConfirmDocumentField;

internal sealed class ConfirmDocumentFieldHandler(
    DocumentReviewAccess review, IAuditLog audit, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock)
    : IRequestHandler<ConfirmDocumentFieldCommand, Result<DocumentFieldResponse>>
{
    public async Task<Result<DocumentFieldResponse>> Handle(ConfirmDocumentFieldCommand request, CancellationToken cancellationToken)
    {
        var context = await review.LoadAsync(request.DocumentId, cancellationToken);
        if (context.IsFailure)
        {
            return OnboardingErrors.Forward<DocumentFieldResponse>(context);
        }

        var document = context.Value.Document;
        var confirmed = document.ConfirmField(request.FieldId, request.FinalValue, request.Resolution, user.UserId, clock.UtcNow);
        if (confirmed.IsFailure)
        {
            return OnboardingErrors.Forward<DocumentFieldResponse>(confirmed);
        }

        audit.Add("DOCUMENT_FIELD_CONFIRMED", "document", document.Id, confirmed.Value.Key);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<DocumentFieldResponse>.Success(
            DocumentMapper.ToField(document, confirmed.Value, await review.NamesAsync(context.Value, cancellationToken)));
    }
}
