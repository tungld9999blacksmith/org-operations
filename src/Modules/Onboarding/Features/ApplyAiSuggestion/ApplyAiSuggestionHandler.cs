namespace HRM.Onboarding.Features.ApplyAiSuggestion;

internal sealed class ApplyAiSuggestionHandler(
    IProcessRecordRepository records, IAuditLog audit, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock)
    : IRequestHandler<ApplyAiSuggestionCommand, Result<AiSuggestionResponse>>
{
    public async Task<Result<AiSuggestionResponse>> Handle(ApplyAiSuggestionCommand request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanView(user))
        {
            return Fail.Denied<AiSuggestionResponse>("Only HR can apply AI suggestions.");
        }

        if (await records.FindSuggestionAsync(request.SuggestionId, cancellationToken) is not { } suggestion)
        {
            return Fail.NotFound<AiSuggestionResponse>("Suggestion", request.SuggestionId);
        }

        var now = clock.UtcNow;
        var applied = suggestion.Apply(user.UserId, now);
        if (applied.IsFailure)
        {
            return OnboardingErrors.Forward<AiSuggestionResponse>(applied);
        }

        records.Add(LibraryItem.Export(suggestion.ProcessId, "AI_TEXT", suggestion.Feature, suggestion.TargetRef, suggestion.Output,
            aiGenerated: true, user.UserId, now));
        audit.Add("AI_SUGGESTION_APPLIED", "ai_suggestion", suggestion.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<AiSuggestionResponse>.Success(AiSuggestionResponse.From(suggestion));
    }
}
