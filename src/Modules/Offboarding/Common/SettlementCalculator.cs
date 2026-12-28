namespace HRM.Offboarding.Common;

/// <summary>Calculates the settlement lines of a leaver from the employment record and the clearances.</summary>
internal sealed class SettlementCalculator(IEmploymentRecords employments, IRecordRepository records, Departments departments)
{
    public async Task<(EmploymentInfo? Employment, IReadOnlyList<Clearance> Clearances, IReadOnlyList<SettlementLine> Lines)> CalculateAsync(
        Leaver leaver, CancellationToken cancellationToken)
    {
        var employment = await employments.FindAsync(leaver.EmployeeId, cancellationToken);
        var clearances = await records.ListAsync<Clearance>([leaver.Id], cancellationToken);
        var all = (await departments.AllAsync(cancellationToken)).ToDictionary(d => d.Id, d => d.Name);
        return (employment, clearances, SettlementLine.Calculate(employment, clearances, id => all.GetValueOrDefault(id)));
    }
}
