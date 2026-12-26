using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Domain;
using HRM.Platform.Abstractions.Messaging;

namespace HRM.Onboarding.Features.CreateProcess;

/// <summary>
/// Creates a Draft process (single or batch) with optional new hires. Operation <c>createProcess</c>.
/// With <see cref="TemplateId"/>, the steps come from the template version effective on the creation date (BR-ONB-02).
/// </summary>
internal sealed record CreateProcessCommand(
    ProcessType Type,
    string Name,
    DateOnly StartDate,
    IReadOnlyList<PersonDraft> People,
    long? TemplateId = null) : ICommand<ProcessDetailResponse>;
