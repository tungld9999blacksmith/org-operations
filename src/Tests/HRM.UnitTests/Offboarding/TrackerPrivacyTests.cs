using HRM.Offboarding.Common;
using HRM.Offboarding.Domain;
using HRM.ProcessKernel;
using HRM.SharedKernel;
using static HRM.UnitTests.Offboarding.OffboardingData;

namespace HRM.UnitTests.Offboarding;

/// <summary>Who sees which task (AC-UC-OFB-13). A new task kind must be decided here for every role.</summary>
public sealed class TrackerPrivacyTests
{
    private static readonly Leaver Self = Case().Leavers.Single();

    private static TrackerItem Item(TrackerKind kind, long? user = null, long? department = null, string? role = null, int phase = 0, long? leaver = null) =>
        new(kind, $"X-{(int)kind}", phase, "Task", "Owner", leaver ?? Self.Id, user, department, role, TrackerStatus.InProgress, 50, "Private result", Now, null);

    private static HashSet<string> Seen(CaseViewer viewer, Func<TrackerKind, TrackerItem>? item = null) =>
        Enum.GetValues<TrackerKind>().Where(k => TrackerPrivacy.CanSee(viewer, item is null ? Item(k) : item(k))).Select(k => k.ToString()).ToHashSet();

    [Fact]
    public void Hr_sees_everything() => Assert.Equal(Enum.GetValues<TrackerKind>().Length, Seen(Viewer(Hr, hr: true)).Count);

    [Fact]
    public void Leaver_never_sees_clearance_settlement_access_or_interview() =>
        Assert.Equal(["Document", "Handover", "HandoverConfirm", "Return", "Step"], Seen(Viewer(Employee, self: Self)).Order());

    [Fact]
    public void Leaver_does_not_see_the_records_of_another_leaver() =>
        Assert.Equal(["Step"], Seen(Viewer(Employee, self: Self), k => Item(k, leaver: 999)));

    [Fact]
    public void An_hr_employee_who_leaves_gets_the_leaver_view() =>
        Assert.DoesNotContain("Clearance", Seen(Viewer(Employee, hr: true, cb: true, self: Self)));

    [Fact]
    public void Manager_does_not_see_money_or_the_interview() =>
        Assert.Equal(["Access", "Handover", "HandoverConfirm", "Return", "Step"], Seen(Viewer(Manager, team: [Self.Id])).Order());

    [Fact]
    public void Cb_sees_everything_but_the_interview()
    {
        var seen = Seen(Viewer(230, cb: true));
        Assert.DoesNotContain("ExitInterview", seen);
        Assert.Contains("Settlement", seen);
    }

    [Fact]
    public void Receiver_sees_only_their_own_items()
    {
        var viewer = Viewer(Receiver, receives: true);
        Assert.Empty(Seen(viewer));
        Assert.Equal(["Handover"], Seen(viewer, k => Item(k, user: k == TrackerKind.Handover ? Receiver : null)));
    }

    [Fact]
    public void Support_sees_work_of_the_department_only_with_a_ticket_or_as_lead()
    {
        Assert.Empty(Seen(Viewer(201, department: It), k => Item(k, department: It)));
        Assert.Empty(Seen(Viewer(201, department: It, ticket: true), k => Item(k, department: 25)));
        Assert.Contains("Clearance", Seen(Viewer(200, department: It, lead: true), k => Item(k, department: It)));
    }

    [Fact]
    public void Results_of_others_are_hidden_from_leavers_and_in_the_clearance_phase_from_managers()
    {
        var step = Item(TrackerKind.Step, department: It);
        var clearanceStep = Item(TrackerKind.Step, department: 25, phase: TrackerBuilder.ClearancePhase);
        var manager = Viewer(Manager, team: [Self.Id]);
        Assert.Null(TrackerPrivacy.Result(Viewer(Employee, self: Self), step));
        Assert.NotNull(TrackerPrivacy.Result(Viewer(Employee, self: Self), Item(TrackerKind.Step, role: OffboardingRoles.Leaver)));
        Assert.NotNull(TrackerPrivacy.Result(manager, step));
        Assert.Null(TrackerPrivacy.Result(manager, clearanceStep));
        Assert.NotNull(TrackerPrivacy.Result(Viewer(Hr, hr: true), clearanceStep));
    }

    [Fact]
    public void Leaver_reads_neutral_words_for_late_work_of_others()
    {
        var step = Item(TrackerKind.Step, department: It);
        Assert.Equal(TrackerPrivacy.BehindSchedule, TrackerPrivacy.DisplayLabel(Viewer(Employee, self: Self), step, TimeStatus.Overdue));
        Assert.Null(TrackerPrivacy.DisplayLabel(Viewer(Hr, hr: true), step, TimeStatus.Overdue));
    }

    [Fact]
    public void Internal_messages_need_work_in_the_case()
    {
        Assert.False(Viewer(Employee, hr: true, self: Self).SeesInternal);
        Assert.False(Viewer(Receiver, receives: true).SeesInternal);
        Assert.False(Viewer(201, receives: true, department: It).SeesInternal);
        Assert.True(Viewer(201, receives: true, department: It, ticket: true).SeesInternal);
        Assert.True(Viewer(Manager, team: [Self.Id]).SeesInternal);
    }
}
