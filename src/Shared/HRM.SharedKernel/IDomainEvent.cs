namespace HRM.SharedKernel;

/// <summary>Event within one module, raised in the same transaction.</summary>
public interface IDomainEvent
{
    DateTimeOffset OccurredAt { get; }
}
