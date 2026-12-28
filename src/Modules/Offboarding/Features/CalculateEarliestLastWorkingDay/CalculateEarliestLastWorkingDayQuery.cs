namespace HRM.Offboarding.Features.CalculateEarliestLastWorkingDay;

/// <summary>Earliest last working day by contract type (BR-OFB-01, BR-OFB-02). Operation <c>calculateEarliestLastWorkingDay</c>.</summary>
internal sealed record CalculateEarliestLastWorkingDayQuery(long EmployeeId, DateOnly? DesiredDate) : IQuery<EarliestLwdResponse>;
