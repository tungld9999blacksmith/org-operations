namespace HRM.SharedKernel;

/// <summary>Gốc aggregate; <see cref="Version"/> là cột concurrency `version` (ADR-013).</summary>
public abstract class AggregateRoot : Entity
{
    public int Version { get; protected set; }
}
