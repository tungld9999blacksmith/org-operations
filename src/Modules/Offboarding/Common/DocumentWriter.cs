using System.Globalization;
using HRM.Platform.Abstractions.AI;

namespace HRM.Offboarding.Common;

/// <summary>Writes the draft of a termination document from a template. AI may only change the wording.</summary>
internal sealed class DocumentWriter(ITextGenerator ai)
{
    public async Task<(string Body, bool AiGenerated)> WriteAsync(
        OffboardingProcess process, Leaver leaver, OffboardingDocType type, IReadOnlyList<(string Title, string? Receiver)> handover, bool useAi,
        CancellationToken cancellationToken)
    {
        var facts = new[]
        {
            leaver.FullName, leaver.JobTitle ?? "employee", leaver.DepartmentName ?? "the company", TimeParser.Format(process.LastWorkingDay), process.Code,
        };
        var template = type switch
        {
            OffboardingDocType.TerminationDecision =>
                "Decision on the end of employment\n\nCase: [[4]]\nEmployee: [[0]]\nJob title: [[1]]\nDepartment: [[2]]\n\n"
                + $"The employment of [[0]] ends on [[3]]. Reason: {ReasonText(process.Reason)}.\n\n"
                + "The company pays what is due within the legal deadline, confirms the insurance period and returns the original papers.",
            OffboardingDocType.HandoverMinutes =>
                "Handover minutes\n\nCase: [[4]]\nHanded over by: [[0]], [[1]], [[2]]\nLast working day: [[3]]\n\nThe receivers confirmed these items:\n"
                + "[[5]]",
            _ =>
                "Employment confirmation\n\nThe company confirms that [[0]] worked as [[1]] in [[2]]. The last working day was [[3]].\n\n"
                + "This confirmation is issued at the request of the employee.",
        };
        var items = handover.Count == 0
            ? "- No item"
            : string.Join('\n', handover.Select(h => string.Create(CultureInfo.InvariantCulture, $"- {h.Title} (received by {h.Receiver ?? "unknown"})")));
        string[] values = [.. facts, items];

        if (useAi && ai.IsEnabled && await RewordAsync(template, values.Length, cancellationToken) is { } reworded)
        {
            return (Limit(Fill(reworded, values)), true);
        }

        return (Limit(Fill(template, values)), false);
    }

    /// <summary>The model never sees names or dates: it gets placeholders. A reply that lost one is not used.</summary>
    private async Task<string?> RewordAsync(string template, int count, CancellationToken cancellationToken)
    {
        var generated = await ai.GenerateAsync(
            "Improve the wording of this HR document. Formal, clear and short, in English. Keep every placeholder such as [[0]] exactly as it is and use "
            + "each as often as the original does. Do not add facts, dates, amounts or names. Return only the document text.",
            template, cancellationToken);
        var text = generated?.Text.Trim();
        return !string.IsNullOrEmpty(text) && Enumerable.Range(0, count).All(i => Count(text, i) == Count(template, i)) ? text : null;
    }

    private static int Count(string text, int index) => text.Split($"[[{index}]]").Length - 1;

    private static string Fill(string text, string[] values)
    {
        // The list of items comes last, so that text typed by users is never searched for placeholders.
        for (var i = 0; i < values.Length; i++)
        {
            text = text.Replace($"[[{i}]]", values[i], StringComparison.Ordinal);
        }

        return text;
    }

    private static string Limit(string text) =>
        text.Length > OffboardingDocument.MaxBodyLength ? text[..OffboardingDocument.MaxBodyLength] : text;

    private static string ReasonText(ResignationReason reason) => reason switch
    {
        ResignationReason.Resignation => "resignation of the employee",
        ResignationReason.ContractEnd => "end of the contract term",
        ResignationReason.ProbationFailed => "probation not passed",
        ResignationReason.MutualAgreement => "agreement of both parties",
        ResignationReason.CompanyTermination => "termination by the company",
        ResignationReason.Retirement => "retirement",
        ResignationReason.EntityTransfer => "transfer to another entity",
        _ => "job abandonment",
    };
}
