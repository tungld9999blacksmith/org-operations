using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Domain;
using HRM.Platform.Abstractions.Messaging;

namespace HRM.Onboarding.Features.UpdateStep;

/// <summary>Updates a step while the process is still Draft; the deadline is recalculated. Operation <c>updateStep</c>.</summary>
internal sealed record UpdateStepCommand(long ProcessId, long StepId, StepDraft Draft, int? Version = null) : ICommand<StepResponse>;
