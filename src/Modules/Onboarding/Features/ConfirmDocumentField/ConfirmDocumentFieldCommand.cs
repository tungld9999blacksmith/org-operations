using System.Text.Json.Serialization;

namespace HRM.Onboarding.Features.ConfirmDocumentField;

/// <summary>HR Admin sets the value of record of a field (BR-DOC-03, 04). Operation <c>confirmDocumentField</c>.</summary>
internal sealed record ConfirmDocumentFieldCommand(long DocumentId, long FieldId, string FinalValue, string? Resolution)
    : ICommand<DocumentFieldResponse>;

internal sealed record FieldConfirmBody([property: JsonRequired] string FinalValue, string? Resolution);
