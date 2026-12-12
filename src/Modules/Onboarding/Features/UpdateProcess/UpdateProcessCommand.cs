using HRM.Onboarding.Common.Responses;
using HRM.Platform.Abstractions.Messaging;

namespace HRM.Onboarding.Features.UpdateProcess;

/// <summary>
/// Updates the process name. <c>Version</c> is the optimistic lock (null = not checked). Operation <c>updateProcess</c>.
/// Notes (<c>notes</c>) in openapi are not stored in this version.
/// </summary>
internal sealed record UpdateProcessCommand(long ProcessId, string? Name, int? Version) : ICommand<ProcessDetailResponse>;
