namespace HRM.Onboarding.Common.Mappers;

internal static class DocumentMapper
{
    public static DocumentResponse ForReview(OnboardingDocument document, NameBook names) => new(
        document.Id, document.DocType, DocumentCatalog.Name(document.DocType), document.Status, document.FileName,
        document.Fields.OrderBy(f => f.Id).Select(f => ToField(document, f, names)).ToList(),
        document.Flags.OrderBy(f => f.Id).Select(f => new DocumentFlagResponse(f.Kind, f.Message, f.IsResolved)).ToList(),
        document.OcrPending, document.SupplementDue, document.SupplementReason);

    /// <summary>
    /// What the new hire sees (us-004.api §10.2). A mismatch is not shown: HR Admin contacts the new hire with a supplement request.
    /// </summary>
    public static DocumentResponse ForNewHire(OnboardingDocument document) => new(
        document.Id, document.DocType, DocumentCatalog.Name(document.DocType), document.Status, document.FileName,
        document.Fields.OrderBy(f => f.Id).Select(f => new DocumentFieldResponse(f.Id, f.Key, DocumentCatalog.Label(document.DocType, f.Key),
            f.OcrValue, f.Confidence, f.FinalValue, f.IsIdentity, null)).ToList(),
        document.Flags.Where(f => f is { IsResolved: false, Kind: DocumentFlagKind.Missing or DocumentFlagKind.Expired }).OrderBy(f => f.Id)
            .Select(f => new DocumentFlagResponse(f.Kind, f.Message, false)).ToList(),
        document.OcrPending, document.SupplementDue, document.Status == DocumentStatus.NeedsSupplement ? document.SupplementReason : null);

    public static DocumentFieldResponse ToField(OnboardingDocument document, DocumentField field, NameBook names) => new(
        field.Id, field.Key, DocumentCatalog.Label(document.DocType, field.Key), field.OcrValue, field.Confidence, field.FinalValue,
        field.IsIdentity, names.Actor(field.ConfirmedBy, OnboardingRoles.OnbHrAdmin));
}
