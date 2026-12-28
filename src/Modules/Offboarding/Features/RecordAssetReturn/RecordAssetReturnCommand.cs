namespace HRM.Offboarding.Features.RecordAssetReturn;

/// <summary>Records the condition on receipt and closes the ledger entry (BR-OFB-14). Operation <c>recordAssetReturn</c>.</summary>
internal sealed record RecordAssetReturnCommand(long ReturnItemId, ReturnRecordBody Body) : ICommand<ReturnItemResponse>;
