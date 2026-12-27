namespace HRM.Onboarding.Features.GetDocumentReview;

/// <summary>Documents of a case with fields and flags. The view is recorded (NFR-SEC-03). Operation <c>getDocumentReview</c>.</summary>
internal sealed record GetDocumentReviewQuery(long CaseId) : IQuery<DocumentReviewResponse>;
