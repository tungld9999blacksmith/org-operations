using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Domain;
using HRM.Platform.Abstractions.Messaging;

namespace HRM.Onboarding.Features.CreateProcess;

/// <summary>Creates a Draft process (single or batch) with optional new hires. Operation <c>createProcess</c>.</summary>
internal sealed record CreateProcessCommand(
    ProcessType Type,
    string Name,
    DateOnly StartDate,
    IReadOnlyList<PersonDraft> People) : ICommand<ProcessDetailResponse>;
