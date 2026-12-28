namespace HRM.Offboarding.Features.CompleteAccessRevocation;

/// <summary>IT confirms that an account is locked (BR-OFB-06). Operation <c>completeAccessRevocation</c>.</summary>
internal sealed record CompleteAccessRevocationCommand(long RevocationId, NoteBody Body) : ICommand<AccessRevocationResponse>;
