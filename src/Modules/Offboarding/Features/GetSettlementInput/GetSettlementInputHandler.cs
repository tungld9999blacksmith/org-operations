namespace HRM.Offboarding.Features.GetSettlementInput;

internal sealed class GetSettlementInputHandler(CaseScope scope, IRecordRepository records, SettlementCalculator calculator)
    : IRequestHandler<GetSettlementInputQuery, Result<SettlementInputResponse>>
{
    private static readonly string[] Roles = [OffboardingRoles.CbStaff, OffboardingRoles.OfbHr, OffboardingRoles.Leaver];

    public async Task<Result<SettlementInputResponse>> Handle(GetSettlementInputQuery request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadLeaverAsync(
            request.LeaverId, Roles, (v, l) => v.IsCb || v.IsHr || v.Self?.Id == l.Id, cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<SettlementInputResponse>(loaded);
        }

        var (process, leaver, viewer) = loaded.Value;
        if ((await records.ListAsync<SettlementInput>([leaver.Id], cancellationToken)).FirstOrDefault() is { } sent)
        {
            return Result.Success(RecordMapper.ToResponse(sent));
        }

        // BR-OFB-12: the leaver sees figures only after they are locked.
        if (viewer.Self?.Id == leaver.Id)
        {
            return Fail.NotFound<SettlementInputResponse>("Settlement of leaver", request.LeaverId);
        }

        var (_, _, lines) = await calculator.CalculateAsync(leaver, cancellationToken);
        return Result.Success(new SettlementInputResponse(
            leaver.Id, process.LastWorkingDay, process.PaymentDueDate, RecordMapper.ToLines(lines), null, null));
    }
}
