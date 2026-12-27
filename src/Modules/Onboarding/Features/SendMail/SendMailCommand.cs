using System.Text.Json.Serialization;

namespace HRM.Onboarding.Features.SendMail;

/// <summary>Queues a mail HR wrote and clicked Send for (BR-ONB-10). Operation <c>sendMail</c>.</summary>
internal sealed record SendMailCommand(
    long CaseId, long? TemplateId, IReadOnlyList<string> To, string Subject, string Body, bool AiGenerated) : ICommand<bool>;

/// <param name="TemplateId">
/// Optional. Without it the mail counts as the welcome mail (HR-02) and the day 1 data must be complete.
/// </param>
internal sealed record MailSendBody(
    [property: JsonRequired] IReadOnlyList<string> To, [property: JsonRequired] string Subject, [property: JsonRequired] string Body,
    bool? AiGenerated, long? TemplateId);
