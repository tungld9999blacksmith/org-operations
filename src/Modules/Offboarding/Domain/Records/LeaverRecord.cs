namespace HRM.Offboarding.Domain.Records;

/// <summary>
/// A record that belongs to one leaver. <see cref="Leaver"/> is set when the record is created, so records and a new leaver are saved
/// together; it is not loaded by queries: use <see cref="LeaverId"/>.
/// </summary>
internal abstract class LeaverRecord : AggregateRoot
{
    protected LeaverRecord() { }

    protected LeaverRecord(Leaver leaver)
    {
        Leaver = leaver;
        LeaverId = leaver.Id;
    }

    public long LeaverId { get; private set; }
    public Leaver? Leaver { get; private set; }

    protected static Result Conflict(string message, string? target = null) =>
        Result.Failure(ErrorCodes.BusinessConflict, new Error(ErrorCodes.BusinessConflict, message, target));

    protected Result Changed()
    {
        Version++;
        return Result.Success();
    }

    protected static string? Trim(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
