using HRM.Notifications.Interfaces;

namespace HRM.Offboarding.Features.SendSettlementInput;

internal sealed class SendSettlementInputHandler(
    CaseScope scope, IRecordRepository records, SettlementCalculator calculator, NameBookFactory names, IFileStorage files, INotifier notifier,
    IAuditLog audit, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock)
    : IRequestHandler<SendSettlementInputCommand, Result<SettlementInputResponse>>
{
    public async Task<Result<SettlementInputResponse>> Handle(SendSettlementInputCommand request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadLeaverAsync(
            request.LeaverId, [OffboardingRoles.CbStaff], (v, l) => v.IsCb && v.Self?.Id != l.Id, cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<SettlementInputResponse>(loaded);
        }

        var (process, leaver, _) = loaded.Value;
        if (!process.AcceptsWork)
        {
            return Fail.Conflict<SettlementInputResponse>("The case is closed.");
        }

        if ((await records.ListAsync<SettlementInput>([leaver.Id], cancellationToken)).Count > 0)
        {
            return Fail.Conflict<SettlementInputResponse>("The settlement input was already sent and is locked.");
        }

        var (employment, clearances, lines) = await calculator.CalculateAsync(leaver, cancellationToken);
        var open = clearances.Where(c => !c.IsAnswered).ToList();
        if (open.Count > 0 || clearances.Count == 0)
        {
            var book = await names.ForAsync([], cancellationToken);
            var errors = open.Select(c => new Error(ErrorCodes.ClearanceIncomplete,
                $"{book.Department(c.DepartmentId) ?? "A department"} has not answered the clearance.", $"clearance:{c.Id}")).ToList();
            if (errors.Count == 0)
            {
                errors.Add(new Error(ErrorCodes.ClearanceIncomplete, "No clearance was requested for this leaver.", $"leaver:{leaver.Id}"));
            }

            return Result<SettlementInputResponse>.Failure(ErrorCodes.ClearanceIncomplete, errors.ToArray());
        }

        if (employment?.TimesheetThrough is not { } through || through < process.LastWorkingDay)
        {
            return Fail.Conflict<SettlementInputResponse>(
                $"The timesheet is not closed up to {TimeParser.Format(process.LastWorkingDay)}. Send the input after it is closed.");
        }

        var now = clock.UtcNow;
        var fileName = $"settlement-{process.Code}-{leaver.EmployeeId}.csv";
        var fileKey = await files.SaveAsync(new MemoryStream(SettlementFile.Build(process, leaver, lines)), fileName, "text/csv", cancellationToken);
        try
        {
            var input = new SettlementInput(leaver, process.LastWorkingDay, process.PaymentDueDate, lines, fileKey, user.UserId, now);
            records.Add(input);
            records.Add(LibraryItem.Export(process.Id, "SETTLEMENT_INPUT", fileName, null, fileKey, false, user.UserId, now));
            notifier.ToUser(leaver.EmployeeId, "SETTLEMENT_SENT", "Your final settlement figures are ready to view", Links.LeaverHome);
            audit.Add("SETTLEMENT_SENT", "offboarding_leaver", leaver.Id);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success(RecordMapper.ToResponse(input));
        }
        catch
        {
            // Two requests at the same time: the second one leaves no orphan file behind.
            await files.DeleteAsync(fileKey, CancellationToken.None);
            throw;
        }
    }
}
