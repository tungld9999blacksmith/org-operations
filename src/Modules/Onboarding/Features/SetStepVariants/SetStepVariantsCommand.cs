using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Domain;
using HRM.Platform.Abstractions.Messaging;

namespace HRM.Onboarding.Features.SetStepVariants;

/// <summary>Sets values that differ per person for one group of a step (BR-ONB-18). Operation <c>setStepVariants</c>.</summary>
internal sealed record SetStepVariantsCommand(
    long ProcessId,
    long StepId,
    VariantKind Kind,
    IReadOnlyList<(long PersonId, string Value)> Values) : ICommand<StepResponse>;
