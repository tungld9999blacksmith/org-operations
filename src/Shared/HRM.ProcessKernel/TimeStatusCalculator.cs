namespace HRM.ProcessKernel;

/// <summary>
/// Calculates <see cref="TimeStatus"/> from the deadline, completion time and "now" (server clock).
/// Pure: does not read the system clock or configuration. The caller passes in <c>now</c>.
/// </summary>
public static class TimeStatusCalculator
{
    /// <param name="dueAt">Due time (UTC).</param>
    /// <param name="completedAt">Completion time (UTC), <c>null</c> if not finished.</param>
    /// <param name="now">Server clock (UTC).</param>
    /// <param name="dueSoonWindow">"Due soon" window (proposed 2 hours, BR-ONB-20 still open, configurable).</param>
    public static TimeStatus Calculate(DateTimeOffset dueAt, DateTimeOffset? completedAt, DateTimeOffset now, TimeSpan dueSoonWindow)
    {
        if (completedAt is { } done)
        {
            return done <= dueAt ? TimeStatus.DoneOnTime : TimeStatus.DoneLate;
        }

        if (now > dueAt)
        {
            return TimeStatus.Overdue;
        }

        return dueAt - now <= dueSoonWindow ? TimeStatus.DueSoon : TimeStatus.OnTrack;
    }
}
