namespace HRM.Offboarding.Domain.Records;

internal enum ExitInterviewResult
{
    Done,
    Declined,
}

/// <summary>
/// Exit interview (<c>ofb_exit_interview</c>, BR-OFB-16). The answers are encrypted; no endpoint returns them. Only the reason codes
/// are used, in the aggregated report.
/// </summary>
internal sealed class ExitInterview : LeaverRecord
{
    private ExitInterview() { }

    internal ExitInterview(
        Leaver leaver, ExitInterviewResult result, byte[]? encryptedAnswers, IEnumerable<string> reasonCodes, long actorId, DateTimeOffset now)
        : base(leaver)
    {
        Result = result;
        EncryptedAnswers = encryptedAnswers;
        ReasonCodes = [.. reasonCodes.Distinct()];
        GroupName = leaver.DepartmentName;
        RecordedBy = actorId;
        RecordedAt = now;
    }

    public ExitInterviewResult Result { get; private set; }
    public byte[]? EncryptedAnswers { get; private set; }
    public List<string> ReasonCodes { get; private set; } = [];

    /// <summary>Department at the time of leaving, for the report.</summary>
    public string? GroupName { get; private set; }
    public long RecordedBy { get; private set; }
    public DateTimeOffset RecordedAt { get; private set; }
}

/// <summary>Merges small groups so that nobody can be recognized (BR-OFB-16).</summary>
internal static class ExitReportBuilder
{
    public const string Other = "Other";
    private const int TopReasons = 3;

    public static IReadOnlyList<(string Group, int Count, IReadOnlyList<string> TopReasons)> Build(
        IReadOnlyCollection<(string? Group, IReadOnlyList<string> Reasons)> interviews, int minimumGroup)
    {
        var groups = interviews.GroupBy(i => i.Group ?? Other).ToDictionary(g => g.Key, g => g.ToList());
        var small = groups.Where(g => g.Key == Other || g.Value.Count < minimumGroup).ToList();
        var result = groups.Except(small).OrderBy(g => g.Key, StringComparer.Ordinal).Select(g => Row(g.Key, g.Value)).ToList();
        var merged = small.SelectMany(g => g.Value).ToList();

        // Still too small after merging: leave it out instead of showing a group below the limit.
        if (merged.Count >= minimumGroup)
        {
            result.Add(Row(Other, merged));
        }

        return result;
    }

    private static (string, int, IReadOnlyList<string>) Row(string group, List<(string? Group, IReadOnlyList<string> Reasons)> items) =>
        (group, items.Count, items.SelectMany(i => i.Reasons).GroupBy(r => r)
            .OrderByDescending(g => g.Count()).ThenBy(g => g.Key, StringComparer.Ordinal).Take(TopReasons).Select(g => g.Key).ToList());
}
