using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Domain;
using HRM.Platform.Abstractions.Messaging;

namespace HRM.Onboarding.Features.AddProcessPeople;

/// <summary>Adds new hires to a Draft process. Operation <c>addProcessPeople</c>.</summary>
internal sealed record AddProcessPeopleCommand(long ProcessId, IReadOnlyList<PersonDraft> People)
    : ICommand<PeopleImportResponse>;
