using System.Globalization;
using System.Text;

namespace HRM.Onboarding.Common.Ai;

/// <summary>
/// Text sent to the model: only what the feature needs, with the names of the new hires replaced. The generator masks the rest
/// (emails, phone and identity numbers, NFR-AI-02).
/// </summary>
internal sealed class AiContext
{
    private readonly List<(string Name, string Placeholder)> _names;

    private AiContext(OnboardingProcess process) =>
        _names = process.People.Select(p => p.FullName).Distinct()
            .Select((name, i) => (name, $"[PERSON_{i + 1}]")).OrderByDescending(x => x.name.Length).ToList();

    public string Text { get; private init; } = string.Empty;

    public static AiContext Build(OnboardingProcess process, PrepTask? task, ProcessStep? step, string? prompt)
    {
        var text = new StringBuilder()
            .AppendLine(CultureInfo.InvariantCulture, $"Process: {process.Name} ({process.Type})")
            .AppendLine(CultureInfo.InvariantCulture, $"Start date: {process.StartDate:dd'/'MM'/'yyyy}");
        if (task is not null)
        {
            text.AppendLine(CultureInfo.InvariantCulture, $"Task: {task.Text}")
                .AppendLine(CultureInfo.InvariantCulture, $"Responsible: {task.AssigneeType}")
                .AppendLine(CultureInfo.InvariantCulture, $"Due: {task.DueAt:dd'/'MM'/'yyyy}");
            foreach (var note in task.Notes.OrderBy(n => n.At))
            {
                text.AppendLine(CultureInfo.InvariantCulture, $"Note: {note.Text}");
            }

            step ??= task.StepId is { } stepId ? process.FindActiveStep(stepId) : null;
        }

        foreach (var item in step is not null ? [step] : task is null ? process.ActiveSteps : [])
        {
            text.AppendLine(CultureInfo.InvariantCulture,
                $"Step: {item.Title}; phase {item.Phase}; working day {item.DayOffset:+0;-0;0}; location {item.Location ?? "missing"}; "
                + $"owner {(item.HasOwner ? "set" : "missing")}");
            foreach (var outcome in item.Outcomes)
            {
                text.AppendLine(CultureInfo.InvariantCulture, $"Expected outcome: {outcome.Text}");
            }
        }

        if (!string.IsNullOrWhiteSpace(prompt))
        {
            text.AppendLine(CultureInfo.InvariantCulture, $"Request from HR: {prompt.Trim()}");
        }

        var context = new AiContext(process);
        return new AiContext(process) { Text = context.Replace(text.ToString(), x => x.Name, x => x.Placeholder) };
    }

    public string Restore(string text) => Replace(text, x => x.Placeholder, x => x.Name);

    private string Replace(string text, Func<(string Name, string Placeholder), string> from, Func<(string Name, string Placeholder), string> to) =>
        _names.Aggregate(text, (current, name) => current.Replace(from(name), to(name), StringComparison.OrdinalIgnoreCase));
}
