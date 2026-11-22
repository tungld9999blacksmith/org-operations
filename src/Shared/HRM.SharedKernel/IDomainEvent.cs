namespace HRM.SharedKernel;

/// <summary>Sự kiện trong một module, phát trong cùng transaction.</summary>
public interface IDomainEvent
{
    DateTimeOffset OccurredAt { get; }
}
