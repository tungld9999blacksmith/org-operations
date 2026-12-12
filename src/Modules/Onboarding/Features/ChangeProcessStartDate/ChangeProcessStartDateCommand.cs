using HRM.Onboarding.Common.Responses;
using HRM.Platform.Abstractions.Messaging;

namespace HRM.Onboarding.Features.ChangeProcessStartDate;

/// <summary>Changes D0 and recalculates every unfinished deadline (BR-ONB-03). Operation <c>changeProcessStartDate</c>.</summary>
internal sealed record ChangeProcessStartDateCommand(long ProcessId, DateOnly StartDate, int? Version)
    : ICommand<StartDateChangeResponse>;
