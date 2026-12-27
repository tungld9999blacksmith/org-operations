using System.Text.Json.Serialization;

namespace HRM.Onboarding.Features.RecordConsent;

/// <summary>The new hire agrees to the processing of their data, OCR and AI included (BR-DOC-01). Operation <c>recordConsent</c>.</summary>
internal sealed record RecordConsentCommand(string PolicyVersion, bool Agreed) : ICommand<ConsentResponse>;

internal sealed record ConsentBody([property: JsonRequired] string PolicyVersion, [property: JsonRequired] bool Agreed);

internal sealed record ConsentResponse(long Id, string PolicyVersion, DateTimeOffset AgreedAt);
