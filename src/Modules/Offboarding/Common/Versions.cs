namespace HRM.Offboarding.Common;

internal static class Versions
{
    /// <summary>The client sends the version it read; a different version means that somebody else changed the case.</summary>
    public static Error? Problem(OffboardingProcess process, int? expected) =>
        expected is null || expected == process.Version
            ? null
            : new Error(ErrorCodes.BusinessConflict, "Somebody else changed this case. Reload the page and try again.", "version");
}
