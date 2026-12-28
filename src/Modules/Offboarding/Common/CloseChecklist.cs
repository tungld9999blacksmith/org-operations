namespace HRM.Offboarding.Common;

/// <summary>What is missing before a case can close (BR-OFB-15).</summary>
internal static class CloseChecklist
{
    public static IReadOnlyList<Error> Missing(
        OffboardingProcess process, IReadOnlyList<ReturnItem> returns, IReadOnlyList<AccessRevocation> access, IReadOnlyList<Clearance> clearances,
        IReadOnlyList<SettlementInput> settlements, IReadOnlyList<OffboardingDocument> documents, IReadOnlyList<TicketSummary> tickets)
    {
        var errors = new List<Error>();
        foreach (var leaver in process.CurrentLeavers)
        {
            void Add(string message) => errors.Add(new Error("BR-OFB-15", $"{leaver.FullName}: {message}", $"leaver:{leaver.Id}"));

            if (leaver.HandoverConfirmedAt is null)
            {
                Add("the line manager has not confirmed the handover.");
            }

            Count(returns.Count(r => r.LeaverId == leaver.Id && r.IsPending), "asset not returned", "assets not returned");
            Count(access.Count(a => a.LeaverId == leaver.Id && a.DoneAt is null), "account not locked", "accounts not locked");
            Count(clearances.Count(c => c.LeaverId == leaver.Id && !c.IsAnswered), "clearance without an answer", "clearances without an answer");
            if (clearances.All(c => c.LeaverId != leaver.Id))
            {
                Add("no clearance was requested.");
            }

            if (settlements.All(s => s.LeaverId != leaver.Id))
            {
                Add("the settlement input was not sent to Payroll.");
            }

            var own = documents.Where(d => d.LeaverId == leaver.Id).ToList();
            foreach (var type in OffboardingDocument.Mandatory.Where(t => own.All(d => d.DocType != t || d.Status == OffboardingDocStatus.Draft)))
            {
                Add(type == OffboardingDocType.TerminationDecision
                    ? "the termination decision was not issued."
                    : "the handover minutes were not issued.");
            }

            void Count(int count, string one, string many)
            {
                if (count > 0)
                {
                    Add($"{count} {(count == 1 ? one : many)}.");
                }
            }
        }

        // BR-OFB-15: the recovery tickets themselves must be closed too, not only their records.
        var recoverySteps = process.ActiveSteps.Where(s => s.Purpose is StepPurpose.Recovery or StepPurpose.AccountLock).Select(s => s.Id).ToHashSet();
        errors.AddRange(tickets
            .Where(t => t.IsOpen && t.SourceModule == StepTickets.StepModule && recoverySteps.Contains(t.SourceRef))
            .Select(t => new Error("BR-OFB-15", $"Ticket {t.Code} is still open: {t.Title}.", $"ticket:{t.Id}")));
        return errors;
    }
}
