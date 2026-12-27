using HRM.Onboarding.Common.Documents;

namespace HRM.Onboarding.Features.AcceptDocument;

internal sealed class AcceptDocumentHandler(
    DocumentReviewAccess review, IAuditLog audit, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock)
    : IRequestHandler<AcceptDocumentCommand, Result<DocumentResponse>>
{
    public async Task<Result<DocumentResponse>> Handle(AcceptDocumentCommand request, CancellationToken cancellationToken)
    {
        var context = await review.LoadAsync(request.DocumentId, cancellationToken);
        if (context.IsFailure)
        {
            return OnboardingErrors.Forward<DocumentResponse>(context);
        }

        var accepted = context.Value.Document.Accept(user.UserId, clock.UtcNow);
        if (accepted.IsFailure)
        {
            return OnboardingErrors.Forward<DocumentResponse>(accepted);
        }

        audit.Add("DOCUMENT_ACCEPTED", "document", request.DocumentId);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<DocumentResponse>.Success(await review.ToResponseAsync(context.Value, cancellationToken));
    }
}
