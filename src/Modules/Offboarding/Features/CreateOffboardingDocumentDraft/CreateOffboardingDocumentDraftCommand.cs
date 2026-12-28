namespace HRM.Offboarding.Features.CreateOffboardingDocumentDraft;

/// <summary>Drafts a termination document from a template, optionally worded by AI. Operation <c>createOffboardingDocumentDraft</c>.</summary>
internal sealed record CreateOffboardingDocumentDraftCommand(long LeaverId, DocumentDraftBody Body) : ICommand<OffboardingDocumentResponse>;
