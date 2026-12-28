using System.Text.RegularExpressions;

namespace HRM.Offboarding.Features.RecordExitInterview;

internal sealed partial class RecordExitInterviewValidator : AbstractValidator<RecordExitInterviewCommand>
{
    public RecordExitInterviewValidator()
    {
        RuleFor(x => x.Body.Status).IsInEnum().WithMessage("Select done or declined.").OverridePropertyName("status");
        RuleFor(x => x.Body.Answers).Must((x, answers) => x.Body.Status != ExitInterviewResult.Done || answers?.Count > 0 || x.Body.ReasonCodes?.Count > 0)
            .WithMessage("Enter at least one answer or one reason.")
            .Must((x, answers) => x.Body.Status != ExitInterviewResult.Declined || (answers is null or { Count: 0 } && x.Body.ReasonCodes is null or { Count: 0 }))
            .WithMessage("Remove the answers and reasons, or select done.")
            .Must(answers => answers is null || answers.Count <= 50).WithMessage("Send at most 50 answers.").OverridePropertyName("answers");
        RuleForEach(x => x.Body.Answers)
            .Must(a => a is { QuestionId: { Length: > 0 and <= 50 }, Answer: { Length: <= 4000 } } && !string.IsNullOrWhiteSpace(a.Answer))
            .WithMessage("Enter a question ID and an answer of at most 4000 characters.").OverridePropertyName("answers");
        RuleFor(x => x.Body.ReasonCodes).Must(c => c is null || c.Count <= 10).WithMessage("Select at most 10 reasons.")
            .OverridePropertyName("reasonCodes");

        // Codes only: free text here would reach the report without encryption.
        RuleForEach(x => x.Body.ReasonCodes).Must(c => c is not null && CodeFormat().IsMatch(c)).WithMessage("Select a reason from the list.")
            .OverridePropertyName("reasonCodes");
    }

    [GeneratedRegex(@"\A[A-Z_]{2,40}\z")]
    private static partial Regex CodeFormat();
}
