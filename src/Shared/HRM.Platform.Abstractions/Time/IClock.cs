namespace HRM.Platform.Abstractions.Time;

/// <summary>Server clock (NFR-TIME-01). Do not use DateTime.Now in the Domain or in handlers.</summary>
public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
