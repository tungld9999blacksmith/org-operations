using HRM.Onboarding.Common.Files;

namespace HRM.Onboarding.Features.UploadDocument;

/// <summary>
/// Uploads a document of the new hire, by the new hire or by HR for them, and reads it with OCR. Operation <c>uploadDocument</c>.
/// </summary>
internal sealed record UploadDocumentCommand(UploadedFile File, string DocType, long? CaseId) : ICommand<DocumentResponse>;
