using HRM.Onboarding.Common.Files;

namespace HRM.Onboarding.Features.GetDocumentFile;

/// <summary>The uploaded file, for HR and for its owner. Every view is recorded. Operation <c>getDocumentFile</c>.</summary>
internal sealed record GetDocumentFileQuery(long DocumentId) : IQuery<StoredFile>;
