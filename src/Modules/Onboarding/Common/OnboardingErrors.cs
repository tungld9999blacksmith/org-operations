using HRM.SharedKernel;

namespace HRM.Onboarding.Common;

/// <summary>Shared errors for the slices. Messages are in Vietnamese and state what to do.</summary>
internal static class OnboardingErrors
{
    public static Error ProcessNotFound(long processId) =>
        new(ErrorCodes.ResourceNotFound, $"Process not found: {processId}.", null);

    public static Error PersonNotFound(long personId) =>
        new(ErrorCodes.ResourceNotFound, $"New hire not found: {personId} in the process.", null);

    public static Error StepNotFound(long stepId) =>
        new(ErrorCodes.ResourceNotFound, $"Step not found: {stepId} in the process.", null);

    public static Error PrepTaskNotFound(long prepTaskId) =>
        new(ErrorCodes.ResourceNotFound, $"Prep task not found: {prepTaskId}.", null);

    /// <summary>Optimistic lock: the client sends the old <c>version</c> (ADR-013).</summary>
    public static Error VersionChanged(int expected, int actual) =>
        new(ErrorCodes.BusinessConflict,
            $"The data has changed (version sent {expected}, current {actual}). Reload the page and try again.",
            "version");

    /// <summary>Converts the error of one Result into another Result type, keeping the code and message.</summary>
    public static Result<T> Forward<T>(Result source) =>
        Result<T>.Failure(source.ErrorCode ?? ErrorCodes.InternalServerError, source.Errors.ToArray());
}
