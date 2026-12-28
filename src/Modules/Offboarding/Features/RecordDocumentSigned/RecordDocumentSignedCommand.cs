namespace HRM.Offboarding.Features.RecordDocumentSigned;

/// <param name="File">Optional until D-OFB-03 decides how signed copies are kept.</param>
internal sealed record RecordDocumentSignedCommand(long DocumentId, UploadedFile? File, DateOnly? SignedAt) : ICommand<OffboardingDocumentResponse>;
