using HRM.Platform.Abstractions.Messaging;
using MediatR;

namespace HRM.Onboarding.Features.DeleteStep;

/// <summary>Xoá mềm chặng khi process còn Nháp. Operation <c>deleteStep</c> (204).</summary>
internal sealed record DeleteStepCommand(long ProcessId, long StepId) : ICommand<Unit>;
