using System.Globalization;
using HRM.Onboarding.Interfaces;
using HRM.Platform.Abstractions.AI;
using Microsoft.Extensions.Options;

namespace HRM.Onboarding.Common.Email;

/// <summary>Fills mail templates with the data of the process. AI may only change the wording (BR-ONB-10).</summary>
internal sealed class MailComposer(
    ICaseRecordRepository records, NameBookFactory names, ITextGenerator ai, IOptions<OnboardingOptions> options)
{
    /// <summary>What a mail about day 1 needs and the process does not have yet (AC-UC-ONB-07).</summary>
    public static IReadOnlyList<Error> FirstDayGaps(OnboardingProcess process)
    {
        if (FirstDayStep(process) is not { } step)
        {
            return [new Error("AC-UC-ONB-07", "Add a step for day 1.", $"process:{process.Id}")];
        }

        var gaps = new List<Error>();
        if (string.IsNullOrWhiteSpace(step.Location))
        {
            gaps.Add(new Error("AC-UC-ONB-07", "Enter the location of the day 1 step.", $"step:{step.Id}"));
        }

        if (!step.HasOwner)
        {
            gaps.Add(new Error("AC-UC-ONB-07", "Choose who welcomes the new hire on day 1.", $"step:{step.Id}"));
        }

        return gaps;
    }

    public async Task<(string Subject, string Body, bool AiGenerated)> ComposeAsync(
        CaseContext context, long templateId, bool aiTone, CancellationToken cancellationToken)
    {
        var (process, onboardingCase, person, _) = context;
        var step = FirstDayStep(process);
        var book = await names.ForAsync(process, cancellationToken);
        var documents = await records.ListDocumentsAsync([onboardingCase.Id], cancellationToken);
        var facts = new MailFacts(
            person.FullName, person.JobTitle, process.StartDate, step?.StartTime, step?.Location,
            book.PersonOrDepartment(step?.OwnerUserId, step?.OwnerDepartmentId), options.Value.PortalUrl,
            DocumentCatalog.Mandatory
                .Where(t => documents.FirstOrDefault(d => d.DocType == t.Code) is not { Status: not (DocumentStatus.NeedsSupplement or DocumentStatus.Deferred) })
                .Select(t => t.Name).ToList());
        var (subject, body) = MailTemplates.Render(templateId, facts);

        return aiTone && ai.IsEnabled && await RewordAsync(body, facts, cancellationToken) is { } reworded
            ? (subject, reworded, true)
            : (subject, body, false);
    }

    /// <summary>The model gets placeholders instead of facts; a reply that lost or repeated a placeholder is not used.</summary>
    private async Task<string?> RewordAsync(string body, MailFacts facts, CancellationToken cancellationToken)
    {
        var values = new[]
            {
                facts.Name, facts.JobTitle, facts.StartDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                facts.StartTime?.ToString("HH:mm", CultureInfo.InvariantCulture), facts.Location, facts.Host, facts.PortalUrl,
            }
            .OfType<string>().Where(v => !string.IsNullOrWhiteSpace(v) && body.Contains(v, StringComparison.Ordinal))
            .Distinct().OrderByDescending(v => v.Length).ToList();
        var template = body;
        for (var i = 0; i < values.Count; i++)
        {
            template = template.Replace(values[i], $"[[{i}]]", StringComparison.Ordinal);
        }

        var generated = await ai.GenerateAsync(
            "Rewrite this HR mail in a warm, short and professional tone, in English. Keep every placeholder such as [[0]] exactly as it is and "
            + "use each as often as the original does. Keep the list of documents. Do not add facts, dates, names or links. Return only the mail text.",
            template, cancellationToken);
        if (generated is null || string.IsNullOrWhiteSpace(generated.Text))
        {
            return null;
        }

        var text = generated.Text.Trim();
        for (var i = 0; i < values.Count; i++)
        {
            var placeholder = $"[[{i}]]";
            if (Count(text, placeholder) != Count(template, placeholder))
            {
                return null;
            }

            text = text.Replace(placeholder, values[i], StringComparison.Ordinal);
        }

        return text.Contains("[[", StringComparison.Ordinal) || text.Length > OnboardingMail.MaxBodyLength ? null : text;
    }

    private static int Count(string text, string part) => text.Split(part).Length - 1;

    private static ProcessStep? FirstDayStep(OnboardingProcess process) =>
        process.ActiveSteps.Where(s => s.Phase == StepPhase.Day1).OrderBy(s => s.DayOffset).ThenBy(s => s.StartTime ?? TimeOnly.MaxValue).FirstOrDefault();
}
