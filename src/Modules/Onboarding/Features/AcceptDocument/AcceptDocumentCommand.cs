namespace HRM.Onboarding.Features.AcceptDocument;

/// <summary>HR Admin accepts a document without open flags (BR-DOC-04). Operation <c>acceptDocument</c>.</summary>
internal sealed record AcceptDocumentCommand(long DocumentId) : ICommand<DocumentResponse>;
