using System.Text.Json.Serialization;

namespace HRM.Onboarding.Features.UpdateDocumentFields;

/// <summary>The new hire corrects the values before submitting. Operation <c>updateDocumentFields</c>.</summary>
internal sealed record UpdateDocumentFieldsCommand(long DocumentId, IReadOnlyList<FieldValueBody> Fields) : ICommand<DocumentResponse>;

internal sealed record FieldsUpdateBody([property: JsonRequired] IReadOnlyList<FieldValueBody> Fields);

internal sealed record FieldValueBody([property: JsonRequired] string Key, [property: JsonRequired] string Value);
