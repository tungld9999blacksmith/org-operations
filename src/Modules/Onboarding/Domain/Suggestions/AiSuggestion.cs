namespace HRM.Onboarding.Domain.Suggestions;

internal enum SuggestionStatus
{
    Pending,
    Applied,
    Dismissed,
}

/// <summary>
/// Text drafted by AI, waiting for HR (BR-COM-02). Applying it only records the decision and files the text under exports:
/// AI never changes the process itself.
/// </summary>
internal sealed class AiSuggestion : Entity
{
    public const string LabelText = "AI suggestion";

    private AiSuggestion() { }

    public AiSuggestion(
        string feature, string targetRef, long processId, string output, string? model, string promptVersion, long actorId, DateTimeOffset now)
    {
        Feature = feature;
        TargetRef = targetRef;
        ProcessId = processId;
        Output = output;
        Model = model;
        PromptVersion = promptVersion;
        Status = SuggestionStatus.Pending;
        RequestedBy = actorId;
        RequestedAt = now;
    }

    public string Feature { get; private set; } = string.Empty;
    public string TargetRef { get; private set; } = string.Empty;
    public long ProcessId { get; private set; }
    public string Output { get; private set; } = string.Empty;
    public string? Model { get; private set; }
    public string PromptVersion { get; private set; } = string.Empty;
    public SuggestionStatus Status { get; private set; }
    public long RequestedBy { get; private set; }
    public DateTimeOffset RequestedAt { get; private set; }
    public DateTimeOffset? AppliedAt { get; private set; }
    public long? AppliedBy { get; private set; }

    public Result Apply(long actorId, DateTimeOffset now)
    {
        if (Status != SuggestionStatus.Pending)
        {
            return Result.Failure(ErrorCodes.BusinessConflict,
                new Error(ErrorCodes.BusinessConflict, "The suggestion has already been handled.", "status"));
        }

        Status = SuggestionStatus.Applied;
        AppliedAt = now;
        AppliedBy = actorId;
        return Result.Success();
    }
}
