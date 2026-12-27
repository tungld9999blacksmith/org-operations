using HRM.Notifications.Interfaces;
using HRM.Onboarding.Common.Documents;

namespace HRM.Onboarding.Features.VerifyOriginalDocument;

internal sealed class VerifyOriginalDocumentHandler(
    DocumentReviewAccess review, INotifier notifier, IAuditLog audit, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock)
    : IRequestHandler<VerifyOriginalDocumentCommand, Result<DocumentResponse>>
{
    public async Task<Result<DocumentResponse>> Handle(VerifyOriginalDocumentCommand request, CancellationToken cancellationToken)
    {
        var context = await review.LoadAsync(request.DocumentId, cancellationToken);
        if (context.IsFailure)
        {
            return OnboardingErrors.Forward<DocumentResponse>(context);
        }

        var document = context.Value.Document;
        var verified = document.VerifyOriginal(request.OriginalReturned, request.Differences, user.UserId, clock.UtcNow);
        if (verified.IsFailure)
        {
            return OnboardingErrors.Forward<DocumentResponse>(verified);
        }

        var differs = document.Status == DocumentStatus.NeedsSupplement;
        if (differs)
        {
            notifier.SupplementRequested(context.Value);
        }

        audit.Add(differs ? "DOCUMENT_ORIGINAL_DIFFERS" : "DOCUMENT_ORIGINAL_VERIFIED", "document", document.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<DocumentResponse>.Success(await review.ToResponseAsync(context.Value, cancellationToken));
    }
}
