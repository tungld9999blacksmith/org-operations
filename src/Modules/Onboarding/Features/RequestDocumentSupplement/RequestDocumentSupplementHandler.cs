using HRM.Notifications.Interfaces;
using HRM.Onboarding.Common.Documents;

namespace HRM.Onboarding.Features.RequestDocumentSupplement;

internal sealed class RequestDocumentSupplementHandler(
    DocumentReviewAccess review, INotifier notifier, IAuditLog audit, IUnitOfWork unitOfWork)
    : IRequestHandler<RequestDocumentSupplementCommand, Result<DocumentResponse>>
{
    public async Task<Result<DocumentResponse>> Handle(RequestDocumentSupplementCommand request, CancellationToken cancellationToken)
    {
        var context = await review.LoadAsync(request.DocumentId, cancellationToken);
        if (context.IsFailure)
        {
            return OnboardingErrors.Forward<DocumentResponse>(context);
        }

        var document = context.Value.Document;
        var requested = document.RequestSupplement(request.Reason);
        if (requested.IsFailure)
        {
            return OnboardingErrors.Forward<DocumentResponse>(requested);
        }

        notifier.SupplementRequested(context.Value);
        audit.Add("DOCUMENT_SUPPLEMENT_REQUESTED", "document", document.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<DocumentResponse>.Success(await review.ToResponseAsync(context.Value, cancellationToken));
    }
}
