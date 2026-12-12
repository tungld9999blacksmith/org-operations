using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Domain;
using HRM.Platform.Abstractions.Messaging;

namespace HRM.Onboarding.Features.CreateStep;

/// <summary>Adds a step to a Draft process. Operation <c>createStep</c>.</summary>
internal sealed record CreateStepCommand(long ProcessId, StepDraft Draft) : ICommand<StepResponse>;
