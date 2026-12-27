using HRM.Onboarding.Common.Ai;
using HRM.Platform.Abstractions.AI;

namespace HRM.Onboarding.Features.RequestAiSuggestion;

internal sealed class RequestAiSuggestionHandler(
    IProcessRepository processes, IProcessRecordRepository records, ITextGenerator ai, IAuditLog audit, IUnitOfWork unitOfWork, ICurrentUser user,
    IClock clock)
    : IRequestHandler<RequestAiSuggestionCommand, Result<AiSuggestionResponse>>
{
    public async Task<Result<AiSuggestionResponse>> Handle(RequestAiSuggestionCommand request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanView(user))
        {
            return Fail.Denied<AiSuggestionResponse>("Only HR can use the AI assistant.");
        }

        var feature = AiFeatures.Find(request.Feature)!;
        if (await FindTargetAsync(feature, request.TargetRef, cancellationToken) is not var (process, task, step))
        {
            return Fail.Invalid<AiSuggestionResponse>($"Select an existing item, for example {feature.Target}:12.", "targetRef");
        }

        var context = AiContext.Build(process, task, step, request.Prompt);
        var generated = ai.IsEnabled
            ? await ai.GenerateAsync($"{AiFeatures.SystemPrompt}\n\nTask: {feature.Task}", context.Text, cancellationToken)
            : null;
        if (generated is null || AiFeatures.Clean(feature, generated.Text) is not { } output)
        {
            // us-005.agent §11: HR continues by hand.
            return Fail.Of<AiSuggestionResponse>(
                ErrorCodes.InternalServerError, "The assistant is temporarily unavailable. Continue by hand.", null);
        }

        var suggestion = new AiSuggestion(feature.Name, request.TargetRef, process.Id, context.Restore(output), generated.Model,
            AiFeatures.PromptVersion, user.UserId, clock.UtcNow);
        records.Add(suggestion);
        audit.Add("AI_SUGGESTION_REQUESTED", "process", process.Id, feature.Name);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<AiSuggestionResponse>.Success(AiSuggestionResponse.From(suggestion));
    }

    private async Task<(OnboardingProcess Process, PrepTask? Task, ProcessStep? Step)?> FindTargetAsync(
        AiFeature feature, string targetRef, CancellationToken cancellationToken)
    {
        if (targetRef.Split(':') is not [var kind, var number] || kind != feature.Target || !long.TryParse(number, out var id))
        {
            return null;
        }

        switch (kind)
        {
            case "prepTask":
                return await processes.FindByPrepTaskAsync(id, cancellationToken) is { } withTask
                    ? (withTask, withTask.PrepTasks.First(t => t.Id == id), null) : null;
            case "step":
                return await processes.FindByStepAsync(id, cancellationToken) is { } withStep && withStep.FindActiveStep(id) is { } step
                    ? (withStep, null, step) : null;
            default:
                return await processes.FindAsync(id, cancellationToken) is { } process ? (process, null, null) : null;
        }
    }
}
