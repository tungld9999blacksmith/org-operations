namespace HRM.Onboarding.Common.Documents;

internal sealed record ReviewContext(OnboardingDocument Document, CaseContext Case);

/// <summary>Loads a document for a decision of HR Admin (BR-DOC-05).</summary>
internal sealed class DocumentReviewAccess(ICaseRecordRepository records, CaseAccess cases, NameBookFactory names, ICurrentUser user)
{
    public async Task<Result<ReviewContext>> LoadAsync(long documentId, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.IsHrAdmin(user))
        {
            return Fail.Denied<ReviewContext>("Only HR Admin can review documents.");
        }

        if (await records.FindDocumentAsync(documentId, cancellationToken) is not { } document)
        {
            return Fail.NotFound<ReviewContext>("Document", documentId);
        }

        var context = await cases.LoadAsync(document.CaseId, cancellationToken);
        if (context.IsFailure)
        {
            return OnboardingErrors.Forward<ReviewContext>(context);
        }

        return context.Value.Case.IsActive
            ? Result<ReviewContext>.Success(new ReviewContext(document, context.Value))
            : Fail.Conflict<ReviewContext>("The case is closed or being cancelled.", $"case:{document.CaseId}");
    }

    public async Task<DocumentResponse> ToResponseAsync(ReviewContext context, CancellationToken cancellationToken) =>
        DocumentMapper.ForReview(context.Document, await NamesAsync(context, cancellationToken));

    public Task<NameBook> NamesAsync(ReviewContext context, CancellationToken cancellationToken) =>
        names.ForAsync([context.Case.Process], context.Document.Fields.Select(f => f.ConfirmedBy), cancellationToken);
}
