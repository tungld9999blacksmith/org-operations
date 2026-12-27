using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Common;

internal enum WorkItemKind
{
    Step,
    Outcome,
    PrepTask,
    Ticket,
}

/// <param name="Covered">Another item stands for the same work (the ticket or the outcomes of a step), so it is not reminded twice.</param>
internal sealed record WorkItem(
    WorkItemKind Kind, long Ref, string Title, ItemHolder Holder, OnboardingProcess Process, DateTimeOffset DueAt, bool Covered = false);

/// <summary>Open work of the running processes. The board and the reminder job share it, so "overdue" means one thing (BR-ONB-20).</summary>
internal static class WorkItems
{
    public static IEnumerable<WorkItem> Open(OnboardingProcess process, IEnumerable<TicketSummary> openTickets)
    {
        foreach (var step in process.ActiveSteps.Where(s => s is { IsTracked: true, CompletedAt: null }))
        {
            var owner = step.HasOwner ? new ItemHolder("OWNER", step.OwnerUserId, step.OwnerDepartmentId) : new ItemHolder(CaseEvaluator.RoleHr);
            yield return new WorkItem(WorkItemKind.Step, step.Id, step.Title, owner, process, step.DueAt,
                Covered: step.HasOpenTicket || step.Outcomes.Any(o => !o.IsDone));

            foreach (var outcome in step.Outcomes.Where(o => !o.IsDone))
            {
                yield return new WorkItem(WorkItemKind.Outcome, outcome.Id, outcome.Text, HolderOf(outcome), process, step.DueAt);
            }
        }

        foreach (var task in process.PrepTasks.Where(t => t is { IsDone: false, DueAt: not null }))
        {
            yield return new WorkItem(WorkItemKind.PrepTask, task.Id, task.Text,
                CaseEvaluator.HolderOf(task, new ItemHolder(CaseEvaluator.RoleNewHire)), process, task.DueAt!.Value);
        }

        foreach (var ticket in openTickets.Where(t => t.ProcessId == process.Id))
        {
            yield return new WorkItem(WorkItemKind.Ticket, ticket.Id, ticket.Title,
                new ItemHolder("ASSIGNEE", ticket.AssigneeId, ticket.DepartmentId), process, ticket.DueAt);
        }
    }

    private static ItemHolder HolderOf(StepOutcome outcome) => outcome.AssigneeType switch
    {
        OutcomeAssigneeType.User => new ItemHolder("USER", UserId: outcome.AssigneeRef),
        OutcomeAssigneeType.Dept => new ItemHolder("DEPARTMENT", DepartmentId: outcome.AssigneeRef),
        _ => new ItemHolder(CaseEvaluator.RoleNewHire),
    };
}
