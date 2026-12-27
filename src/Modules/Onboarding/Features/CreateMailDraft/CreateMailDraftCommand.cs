using System.Text.Json.Serialization;

namespace HRM.Onboarding.Features.CreateMailDraft;

/// <summary>
/// Text of a mail, filled with the data of the case. Nothing is stored or sent; missing data is listed. Operation <c>createMailDraft</c>.
/// </summary>
internal sealed record CreateMailDraftCommand(long CaseId, long TemplateId, bool AiTone) : ICommand<MailDraftResponse>;

internal sealed record MailDraftBody([property: JsonRequired] long TemplateId, bool? AiTone);

internal sealed record MailDraftResponse(string Subject, string Body, bool AiGenerated, IReadOnlyList<string> Missing);
