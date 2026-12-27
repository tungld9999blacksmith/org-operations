using HRM.Onboarding.Domain;
using HRM.Onboarding.Domain.Cases;
using HRM.Onboarding.Domain.Documents;
using HRM.Onboarding.Domain.Sessions;
using HRM.SharedKernel;
using HRM.UnitTests.Common;

namespace HRM.UnitTests.Onboarding;

public class OutcomeAndCaseTests
{
    private static readonly DateTimeOffset Now = RunningProcess.Now;
    private static readonly CaseFacts NoFacts = new([], null, null, 0, [], []);

    private static IReadOnlyList<CaseItem> Items(OnboardingProcess process, CaseFacts facts) =>
        CaseEvaluator.Items(process, process.Cases.First(), facts, RunningProcess.Schedule);

    [Fact]
    public void A_new_hire_outcome_is_done_only_when_everyone_has_confirmed()
    {
        var process = RunningProcess.With("Nguyễn Hoàng Nam", "Trần Thu Hà");
        var outcome = process.AddOutcome(22, "The laptop works", OutcomeAssigneeType.NewHire, null, 7, Now).Value.WithId(31);

        Assert.True(process.AcknowledgeOutcome(31, 11, 900, "NEW_HIRE", Now).IsSuccess);
        Assert.False(outcome.IsDone);
        Assert.Equal(ErrorCodes.BusinessConflict, process.AcknowledgeOutcome(31, 11, 900, "NEW_HIRE", Now).ErrorCode);
        // The first person is finished even though the outcome is still open.
        Assert.True(Items(process, NoFacts).Single(i => i.Code == "OUT-31").IsDone);

        Assert.True(process.AcknowledgeOutcome(31, 12, 901, "NEW_HIRE", Now).IsSuccess);
        Assert.True(outcome.IsDone);
    }

    [Fact]
    public void A_new_hire_cannot_confirm_an_outcome_of_a_department()
    {
        var process = RunningProcess.With("Nguyễn Hoàng Nam");
        process.AddOutcome(22, "Laptop handed over", OutcomeAssigneeType.Dept, 32, 7, Now).Value.WithId(31);

        Assert.Equal(ErrorCodes.AccessDenied, process.AcknowledgeOutcome(31, 11, 900, "NEW_HIRE", Now).ErrorCode);
    }

    [Fact]
    public void Completing_records_who_did_it_and_reopening_clears_it()
    {
        var process = RunningProcess.With("Nguyễn Hoàng Nam");
        var outcome = process.AddOutcome(22, "Laptop handed over", OutcomeAssigneeType.Dept, 32, 7, Now).Value.WithId(31);

        Assert.True(process.CompleteOutcome(31, "Done at 09:30", onBehalf: true, 7, "ONB_HR", Now).IsSuccess);
        Assert.Equal((7L, "ONB_HR", true), (outcome.CompletedBy!.Value, outcome.CompletedRole, outcome.OnBehalf));
        Assert.True(process.FindActiveStep(22)!.CompletedAt is not null);
        Assert.Equal(ErrorCodes.BusinessConflict, process.CompleteOutcome(31, null, false, 7, null, Now).ErrorCode);

        Assert.True(process.ReopenOutcome(31, 7, Now).IsSuccess);
        Assert.False(outcome.IsDone);
        Assert.Null(outcome.ResultText);
        Assert.Null(process.FindActiveStep(22)!.CompletedAt);
    }

    [Fact]
    public void Removing_the_last_person_who_had_not_confirmed_completes_the_outcome()
    {
        var process = RunningProcess.With("Nguyễn Hoàng Nam", "Trần Thu Hà");
        var outcome = process.AddOutcome(22, "The laptop works", OutcomeAssigneeType.NewHire, null, 7, Now).Value.WithId(31);
        process.AcknowledgeOutcome(31, 11, 900, "NEW_HIRE", Now);

        Assert.True(process.RemovePerson(12, "Declined the offer", 7, Now).IsSuccess);

        Assert.True(outcome.IsDone);
    }

    [Fact]
    public void A_case_is_ready_only_when_every_day_one_item_is_done()
    {
        var process = RunningProcess.With("Nguyễn Hoàng Nam");
        var plan = new IntegrationPlan(51);
        plan.Update(60, [new PlanGoal { Milestone = PlanMilestone.D30, Text = "Finish the training" }], [], 40, Now);
        var documents = DocumentCatalog.Mandatory.Select(type => Accepted(type)).ToList();
        var facts = new CaseFacts(documents, Now, plan, 0, [], []);

        // The step before day one is still open.
        Assert.False(CaseEvaluator.IsReady(Items(process, facts)));
        process.AddOutcome(21, "Laptop is set up", OutcomeAssigneeType.Dept, 32, 7, Now).Value.WithId(31);
        Assert.True(process.CompleteOutcome(31, null, false, 60, "SUPPORT_STAFF", Now).IsSuccess);

        var items = Items(process, facts);
        Assert.DoesNotContain(items, i => i is { DayOne: true, IsDone: false });
        Assert.True(CaseEvaluator.IsReady(items));

        Assert.False(CaseEvaluator.IsReady(Items(process, facts with { WelcomeMailAt = null })));
        Assert.False(CaseEvaluator.IsReady(Items(process, facts with { Documents = documents.Skip(1).ToList() })));
        Assert.False(CaseEvaluator.IsReady(Items(process, facts with { Plan = null })));
    }

    [Fact]
    public void A_deferred_document_does_not_block_day_one_but_blocks_closing()
    {
        var process = RunningProcess.With("Nguyễn Hoàng Nam");
        var documents = DocumentCatalog.Mandatory
            .Select(t => t.Deferrable ? OnboardingDocument.Defer(51, t, new DateOnly(2026, 12, 15), 900, Now) : Accepted(t)).ToList();

        var items = Items(process, NoFacts with { Documents = documents });

        Assert.True(items.Single(i => i.Code == "AD-01").IsDone);
        Assert.False(items.Single(i => i.Code == "NV-11").IsDone);
        Assert.Contains(CaseEvaluator.CloseViolations(items, RunningProcess.Start, new DateOnly(2026, 12, 20)), v => v.Target == "item:NV-11");
    }

    [Fact]
    public void A_case_cannot_close_before_the_start_date()
    {
        var violation = Assert.Single(CaseEvaluator.CloseViolations([], RunningProcess.Start, RunningProcess.Start.AddDays(-1)));
        Assert.Equal("startDate", violation.Target);
        Assert.Empty(CaseEvaluator.CloseViolations([], RunningProcess.Start, RunningProcess.Start));
    }

    [Fact]
    public void Attendance_counts_attempts_and_reports_who_used_them_up()
    {
        var session = new OnboardingSession("Orientation", Now, Now.AddHours(2), "Room 501", [51, 52, 51], 7, Now);
        Assert.Equal(2, session.Attendees.Count);

        Assert.Empty(session.Record([(51, true, 60), (52, true, 90)], 80, 2, Now).Value);
        // The same score again is a correction, not a second attempt.
        Assert.Empty(session.Record([(51, true, 60)], 80, 2, Now).Value);
        Assert.Equal([51L], session.Record([(51, true, 70)], 80, 2, Now).Value);

        Assert.Null(session.Attendees.Single(a => a.CaseId == 51).PassedAt);
        Assert.NotNull(session.Attendees.Single(a => a.CaseId == 52).PassedAt);
    }

    [Fact]
    public void Attendance_is_refused_early_and_for_invalid_records()
    {
        var session = new OnboardingSession("Orientation", Now, Now.AddHours(2), null, [51], 7, Now);

        Assert.Equal("records", session.Record([(51, true, null)], 80, 2, Now.AddMinutes(-1)).Errors.Single().Target);
        Assert.Equal(["records[0].caseId", "records[1].score", "records[2].score"],
            session.Record([(99, true, null), (51, true, 101), (51, false, 50)], 80, 2, Now).Errors.Select(e => e.Target));
        Assert.Null(session.Attendees.Single().Present);
    }

    private static OnboardingDocument Accepted(DocumentType type)
    {
        var document = OnboardingDocument.Upload(51, type, "key", "scan.pdf", "application/pdf", false, false, 900, Now);
        document.Submit(Now);
        Assert.True(document.Accept(3, Now).IsSuccess);
        return document;
    }
}
