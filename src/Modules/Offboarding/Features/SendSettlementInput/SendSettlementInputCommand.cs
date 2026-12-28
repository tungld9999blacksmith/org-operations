namespace HRM.Offboarding.Features.SendSettlementInput;

/// <summary>Locks the settlement input and exports the file for Payroll. Operation <c>sendSettlementInput</c>.</summary>
internal sealed record SendSettlementInputCommand(long LeaverId) : ICommand<SettlementInputResponse>;
