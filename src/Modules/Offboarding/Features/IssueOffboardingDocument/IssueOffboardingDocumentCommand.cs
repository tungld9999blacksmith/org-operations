namespace HRM.Offboarding.Features.IssueOffboardingDocument;

/// <summary>Issues a document and records the return of the originals (BR-OFB-11). Operation <c>issueOffboardingDocument</c>.</summary>
internal sealed record IssueOffboardingDocumentCommand(long DocumentId, DocumentIssueBody Body) : ICommand<OffboardingDocumentResponse>;
