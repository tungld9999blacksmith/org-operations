using HRM.SharedKernel;

namespace HRM.Onboarding.Domain;

/// <summary>Values of a step that differ per person (<c>onb_step_variant</c>, BR-ONB-18).</summary>
internal sealed class StepVariant : Entity
{
    private StepVariant() { }

    internal StepVariant(long processPersonId, VariantKind kind, string value)
    {
        ProcessPersonId = processPersonId;
        Kind = kind;
        Value = value;
    }

    public long ProcessPersonId { get; private set; }
    public VariantKind Kind { get; private set; }
    public string Value { get; private set; } = string.Empty;
}
