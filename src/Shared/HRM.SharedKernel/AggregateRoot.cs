namespace HRM.SharedKernel;

/// <summary>Aggregate root; <see cref="Version"/> is the concurrency column `version` (ADR-013).</summary>
public abstract class AggregateRoot : Entity
{
    public int Version { get; protected set; }
}
