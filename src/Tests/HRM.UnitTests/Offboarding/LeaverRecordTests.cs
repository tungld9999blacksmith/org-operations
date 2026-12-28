using System.Text;
using HRM.Offboarding.Common;
using HRM.Offboarding.Domain;
using HRM.Offboarding.Domain.Records;
using HRM.Offboarding.Interfaces;
using HRM.Organization.Interfaces;
using HRM.SharedKernel;
using Microsoft.Extensions.Options;
using static HRM.UnitTests.Offboarding.OffboardingData;

namespace HRM.UnitTests.Offboarding;

public sealed class LeaverRecordTests
{
    private static readonly Leaver Someone = Case().Leavers.Single();

    private static HandoverItem Item() =>
        new(Someone, new HandoverDraft(HandoverKind.Project, "Payroll", Receiver, null, null, null), Schedule, LastDay, Employee, Now);

    [Fact]
    public void Handover_item_can_be_questioned_changed_and_accepted()
    {
        var item = Item();
        Assert.Equal(ErrorCodes.BusinessConflict, item.Respond(HandoverAction.Confirm, null, Receiver, Now).ErrorCode);
        Assert.True(item.Send(Employee, Now));
        Assert.False(item.Send(Employee, Now));
        Assert.Equal(ErrorCodes.ValidationFailed, item.Respond(HandoverAction.Question, " ", Receiver, Now).ErrorCode);
        Assert.True(item.Respond(HandoverAction.Question, "Which one?", Receiver, Now).IsSuccess);
        var draft = new HandoverDraft(HandoverKind.Project, "Payroll v2", Receiver, null, null, null);
        Assert.True(item.Update(draft, Schedule, LastDay, Employee, Now).IsSuccess);
        Assert.True(item.Send(Employee, Now));
        Assert.True(item.Respond(HandoverAction.Confirm, null, Receiver, Now).IsSuccess);
        Assert.Equal((HandoverStatus.Accepted, null, Now), (item.Status, item.Question, item.CompletedAt));
        Assert.Equal(ErrorCodes.BusinessConflict, item.Update(draft, Schedule, LastDay, Employee, Now).ErrorCode);
    }

    [Fact] // BR-OFB-08
    public void No_answer_never_becomes_none_outstanding()
    {
        var clearance = Clearance(Someone, Now);
        Assert.False(clearance.MarkNoResponse(Now));
        Assert.True(clearance.MarkNoResponse(Now.AddSeconds(1)));
        Assert.Equal(ClearanceStatus.NoResponse, clearance.Status);
        Assert.False(clearance.IsAnswered);
        Assert.True(clearance.Submit(ClearanceStatus.NoneOutstanding, null, null, null, false, 250, Now).IsSuccess);
        Assert.Equal(ErrorCodes.BusinessConflict, clearance.Submit(ClearanceStatus.NoneOutstanding, null, null, null, false, 250, Now).ErrorCode);
    }

    [Fact]
    public void An_outstanding_amount_needs_a_basis()
    {
        var clearance = Clearance(Someone);
        Assert.Equal(2, clearance.Submit(ClearanceStatus.Outstanding, 0, null, null, false, 250, Now).Errors.Count);
        Assert.Equal(ClearanceStatus.Pending, clearance.Status);
    }

    [Fact] // BR-OFB-09, BR-OFB-13
    public void Settlement_keeps_disputed_amounts_apart()
    {
        var normal = Clearance(Someone);
        normal.Submit(ClearanceStatus.Outstanding, 500_000, "Advance", null, false, 250, Now);
        var disputed = Clearance(Someone);
        disputed.Submit(ClearanceStatus.Outstanding, 900_000, "Laptop", null, true, 250, Now);

        var lines = SettlementLine.Calculate(
            new EmploymentInfo(Employee, ContractType.Indefinite, Manager, 5.5m, 0, 18, LastDay), [normal, disputed, Clearance(Someone)], _ => "Accounting");

        Assert.Equal([18m, 5.5m, 500_000m, 900_000m], lines.Select(l => l.Value));
        Assert.Equal(SettlementLineKind.DisputedDeduction, lines[^1].Kind);
        Assert.All(lines, l => Assert.NotEmpty(l.Source));
    }

    [Fact] // BR-OFB-14
    public void A_return_is_recorded_once()
    {
        var item = new ReturnItem(Someone, "EQUIPMENT", "LAP-1", It, Now);
        Assert.True(item.Record(ReturnCondition.Missing, "Lost", [], 200, Now).IsSuccess);
        Assert.Equal(ErrorCodes.BusinessConflict, item.Record(ReturnCondition.Good, null, [], 200, Now).ErrorCode);
        Assert.Equal(ReturnCondition.Missing, item.Condition);
    }

    [Fact] // BR-OFB-06
    public void An_account_is_not_locked_while_the_leaver_works()
    {
        var access = new AccessRevocation(Someone, "GITLAB", "a", "GITLAB:a", Schedule.LockAt(LastDay));
        Assert.Equal(ErrorCodes.BusinessConflict, access.Complete(null, 200, Today, LastDay, Now).ErrorCode);
        access.Reschedule(Now);
        Assert.True(access.Complete(null, 200, Today, LastDay, Now).IsSuccess);
    }

    [Fact] // AC-UC-OFB-05
    public void Forwarding_is_shortened_when_the_last_day_moves()
    {
        var access = new AccessRevocation(Someone, AccessRevocation.EmailSystem, "a@example.com", null, Now);
        access.Forward(LastDay.AddDays(30), "m@example.com", Manager);
        access.Reschedule(Now, LastDay.AddDays(10));
        Assert.Equal(LastDay.AddDays(10), access.ForwardingUntil);
    }

    [Fact] // AC-UC-OFB-07
    public void An_ai_draft_is_issued_only_with_reviewed_text()
    {
        var document = new OffboardingDocument(Someone, OffboardingDocType.TerminationDecision, "AI text", true, Hr, Now);
        Assert.Equal(ErrorCodes.BusinessConflict, document.RecordSignature(Today, null, Now).ErrorCode);
        Assert.Equal(ErrorCodes.BusinessConflict, document.Issue(null, false, Hr, Now).ErrorCode);
        Assert.True(document.Issue("Reviewed", false, Hr, Now).IsSuccess);
        Assert.True(document.AiGenerated);
        Assert.True(document.RecordSignature(Today, null, Now).IsSuccess);
        Assert.Equal(OffboardingDocStatus.Signed, document.Status);
    }

    [Fact] // BR-OFB-16
    public void Small_groups_are_merged_or_left_out()
    {
        static (string?, IReadOnlyList<string>)[] Group(string? name, int count) =>
            Enumerable.Repeat((name, (IReadOnlyList<string>)["WORKLOAD"]), count).ToArray();

        var merged = ExitReportBuilder.Build([.. Group("A", 5), .. Group("B", 3), .. Group("C", 2)], 5);
        Assert.Equal([("A", 5), (ExitReportBuilder.Other, 5)], merged.Select(g => (g.Group, g.Count)));
        Assert.Single(ExitReportBuilder.Build([.. Group("A", 5), .. Group("B", 4)], 5));
    }

    [Fact]
    public void Answers_are_encrypted_and_tampering_is_detected()
    {
        var cipher = new AnswerCipher(Options.Create(new OffboardingOptions { ExitInterviewKey = Convert.ToBase64String(new byte[32]) }));
        var plain = Encoding.UTF8.GetBytes("Quá nhiều việc");
        var data = cipher.Encrypt(plain);
        Assert.Equal(plain, cipher.Decrypt(data));
        Assert.NotEqual(data, cipher.Encrypt(plain));
        data[^1] ^= 1;
        Assert.ThrowsAny<System.Security.Cryptography.CryptographicException>(() => cipher.Decrypt(data));
        Assert.False(new AnswerCipher(Options.Create(new OffboardingOptions())).IsConfigured);
    }

    [Fact]
    public void Settlement_file_does_not_run_typed_text_as_a_formula()
    {
        var clearance = Clearance(Someone);
        clearance.Submit(ClearanceStatus.Outstanding, 1, "x", null, false, 250, Now);
        var lines = SettlementLine.Calculate(null, [clearance], _ => "=HYPERLINK(\"a\")");
        Assert.Contains("\"'=HYPERLINK(\"\"a\"\"): x\"", Encoding.UTF8.GetString(SettlementFile.Build(Case(), Someone, lines)));
    }
}
