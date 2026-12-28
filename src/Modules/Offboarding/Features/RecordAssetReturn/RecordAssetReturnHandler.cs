using HRM.Assets.Interfaces;

namespace HRM.Offboarding.Features.RecordAssetReturn;

internal sealed class RecordAssetReturnHandler(
    CaseScope scope, IRecordRepository records, IAssetLedger ledger, IExecutionTickets tickets, Departments departments, ReturnViews views,
    IAuditLog audit, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock, OffboardingSchedule schedule)
    : IRequestHandler<RecordAssetReturnCommand, Result<ReturnItemResponse>>
{
    private static readonly string[] Roles = [OffboardingRoles.SupportStaff, OffboardingRoles.SupportLead];

    public async Task<Result<ReturnItemResponse>> Handle(RecordAssetReturnCommand request, CancellationToken cancellationToken)
    {
        if (!Roles.Any(user.IsInRole))
        {
            return Fail.Denied<ReturnItemResponse>("Only the receiving department can record a return.");
        }

        var item = await records.FindAsync<ReturnItem>(request.ReturnItemId, cancellationToken);
        var loaded = item is null ? null : await scope.LoadLeaverAsync(item.LeaverId, Roles, (v, _) => v.Department is not null, cancellationToken);
        if (item is null || loaded!.IsFailure)
        {
            return Fail.NotFound<ReturnItemResponse>("Return item", request.ReturnItemId);
        }

        var (process, leaver, viewer) = loaded.Value;
        if (!viewer.WorksFor(item.DepartmentId) || viewer.Self?.Id == leaver.Id)
        {
            return Fail.Denied<ReturnItemResponse>("Only the receiving department can record this return.");
        }

        if (!process.AcceptsWork)
        {
            return Fail.Conflict<ReturnItemResponse>("The case is closed.");
        }

        var body = request.Body;
        var evidence = body.EvidenceFileIds ?? [];
        if (!await records.AllFilesExistAsync(evidence, cancellationToken))
        {
            return Fail.Invalid<ReturnItemResponse>("An evidence file does not exist.", "evidenceFileIds");
        }

        var now = clock.UtcNow;
        var recorded = item.Record(body.Condition, body.Note, evidence, user.UserId, now);
        if (recorded.IsFailure)
        {
            return Fail.Forward<ReturnItemResponse>(recorded);
        }

        if (item.AssetCode is { } code)
        {
            await ledger.MarkReturnedAsync(code, user.UserId, now, cancellationToken, ApiNames.Of(body.Condition));
        }

        if (body.Condition != ReturnCondition.Good)
        {
            if (await departments.FindAsync(DepartmentCodes.Accounting, cancellationToken) is not { } accounting)
            {
                var missing = Departments.Missing(DepartmentCodes.Accounting);
                return Result<ReturnItemResponse>.Failure(missing.Code, missing);
            }

            // BR-OFB-14: no amount here. Accounting decides with its own documents.
            var asset = $"{item.AssetKind} {item.AssetCode}";
            var dueAt = schedule.At(process.PaymentDueDate);
            await tickets.CreateAsync(new TicketRequest(
                StepTickets.CompensationModule, item.Id, process.Id, process.Name, TicketKind.Task,
                $"Decide about compensation: {asset} ({ApiNames.Of(body.Condition)})",
                $"{asset} was recorded as {ApiNames.Of(body.Condition)}.\n\nNote: {item.Note}\n\nDecide whether compensation applies and record an amount with "
                + "its basis in the clearance.",
                DescriptionSource.Template, null, null, accounting.Id,
                dueAt > now ? dueAt : schedule.At(WorkingDays.Add(schedule.LocalDate(now), 1)), null, null, null,
                [new TicketPersonRequest(leaver.Id, leaver.FullName, leaver.JobTitle, asset)]), cancellationToken);
        }

        audit.Add("ASSET_RETURN_RECORDED", "return_item", item.Id, ApiNames.Of(body.Condition));
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success((await views.ToResponsesAsync(process, [item], cancellationToken))[0]);
    }
}
