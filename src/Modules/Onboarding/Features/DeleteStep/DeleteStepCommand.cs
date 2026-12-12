using HRM.Platform.Abstractions.Messaging;
using MediatR;

namespace HRM.Onboarding.Features.DeleteStep;

/// <summary>Soft-deletes a step while the process is Draft. Operation <c>deleteStep</c> (204).</summary>
internal sealed record DeleteStepCommand(long ProcessId, long StepId) : ICommand<Unit>;
