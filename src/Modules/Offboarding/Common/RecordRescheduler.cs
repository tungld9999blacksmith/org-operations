namespace HRM.Offboarding.Common;

/// <summary>Moves the deadlines of the leaver records after the last working day changed (AC-UC-OFB-15).</summary>
internal sealed class RecordRescheduler(
    IRecordRepository records, Microsoft.Extensions.Options.IOptions<Interfaces.OffboardingOptions> options, IClock clock, OffboardingSchedule schedule)
{
    public async Task MoveAsync(OffboardingProcess process, CancellationToken cancellationToken)
    {
        var lastWorkingDay = process.LastWorkingDay;
        var ids = process.CurrentLeavers.Select(l => l.Id).ToList();
        foreach (var item in await records.ListAsync<HandoverItem>(ids, cancellationToken))
        {
            item.Reschedule(schedule, lastWorkingDay);
        }

        foreach (var item in await records.ListAsync<ReturnItem>(ids, cancellationToken))
        {
            item.Reschedule(schedule.Due(lastWorkingDay, 0));
        }

        foreach (var clearance in await records.ListAsync<Clearance>(ids, cancellationToken))
        {
            clearance.Reschedule(schedule.ClearanceDue(lastWorkingDay), clock.UtcNow);
        }

        // An immediate lock stays immediate.
        if (process is { LocksAtOnce: true, IsPublished: true })
        {
            return;
        }

        var limit = lastWorkingDay.AddDays(options.Value.ForwardingMaxDays);
        foreach (var access in await records.ListAsync<AccessRevocation>(ids, cancellationToken))
        {
            access.Reschedule(schedule.LockAt(lastWorkingDay), limit);
        }
    }
}
