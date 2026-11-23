using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Domain;
using HRM.Platform.Abstractions.Messaging;

namespace HRM.Onboarding.Features.AddProcessPeople;

/// <summary>Thêm người mới vào process Nháp. Operation <c>addProcessPeople</c>.</summary>
internal sealed record AddProcessPeopleCommand(long ProcessId, IReadOnlyList<PersonDraft> People)
    : ICommand<PeopleImportResponse>;
