namespace HRM.Onboarding.Features.RequestDocumentSupplement;

/// <summary>HR Admin sends a document back with a reason. Operation <c>requestDocumentSupplement</c>.</summary>
internal sealed record RequestDocumentSupplementCommand(long DocumentId, string Reason) : ICommand<DocumentResponse>;
