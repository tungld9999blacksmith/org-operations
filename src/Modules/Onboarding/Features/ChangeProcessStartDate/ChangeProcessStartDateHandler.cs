using HRM.Onboarding.Common;
using HRM.Onboarding.Common.Mappers;
using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Domain;
using HRM.Onboarding.Domain.Repositories;
using HRM.Platform.Abstractions.Persistence;
using HRM.Platform.Abstractions.Security;
using HRM.Platform.Abstractions.Time;
using HRM.SharedKernel;
using MediatR;

using HRM.Notifications.Interfaces;
using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Features.ChangeProcessStartDate;

internal sealed class ChangeProcessStartDateHandler(
    IProcessRepository processes,
    IExecutionTickets tickets,
    StepTickets stepTickets,
    StepOwnership ownership,
    NameBookFactory names,
    INotifier notifier,
    IAuditLog audit,
    ResponseBuilder responses,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IClock clock,
    WorkSchedule schedule)
    : IRequestHandler<ChangeProcessStartDateCommand, Result<StartDateChangeResponse>>
{
    public async Task<Result<StartDateChangeResponse>> Handle(ChangeProcessStartDateCommand request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanManage(currentUser))
        {
            return Result<StartDateChangeResponse>.Failure(ErrorCodes.AccessDenied, OnboardingAccess.Denied("change the start date"));
        }

        var process = await processes.FindAsync(request.ProcessId, cancellationToken);
        if (process is null)
        {
            return Result<StartDateChangeResponse>.Failure(ErrorCodes.ResourceNotFound, OnboardingErrors.ProcessNotFound(request.ProcessId));
        }

        if (request.Version is { } expected && expected != process.Version)
        {
            return Result<StartDateChangeResponse>.Failure(ErrorCodes.BusinessConflict,
                OnboardingErrors.VersionChanged(expected, process.Version));
        }

        var now = clock.UtcNow;
        var changed = process.ChangeStartDate(request.StartDate, schedule.LocalDate(now), schedule, currentUser.UserId, now);
        if (changed.IsFailure)
        {
            return OnboardingErrors.Forward<StartDateChangeResponse>(changed);
        }

        var book = await names.ForAsync(process, cancellationToken);
        var busy = new List<BusyAssigneeResponse>();
        foreach (var step in process.ActiveSteps.Where(s => s.CompletedAt is null))
        {
            if (step.HasOpenTicket)
            {
                await tickets.RescheduleAsync(StepTickets.StepModule, step.Id, step.DueAt, stepTickets.When(process, step), cancellationToken);
            }

            if (step.OwnerUserId is { } ownerId && await ownership.IsBusyAsync(process, step, ownerId, cancellationToken))
            {
                busy.Add(new BusyAssigneeResponse(step.Id, ownerId, book.Person(ownerId) ?? $"User {ownerId}"));
            }
        }

        // BR-ONB-03: everybody involved is told, not only the ticket holders.
        var title = $"{process.Name}: the start date is now {process.StartDate:dd'/'MM'/'yyyy}";
        foreach (var onboardingCase in process.Cases.Where(c => c.IsActive))
        {
            if (onboardingCase.PortalUserId is { } portalUserId)
            {
                notifier.ToUser(portalUserId, "START_DATE_CHANGED", title, "/portal");
            }
        }

        foreach (var managerId in process.IsDraft ? [] : process.ActivePeople.Select(p => p.ManagerId).OfType<long>().Distinct())
        {
            notifier.ToUser(managerId, "START_DATE_CHANGED", title, $"/onboarding/processes/{process.Id}");
        }

        audit.Add("START_DATE_CHANGED", "process", process.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<StartDateChangeResponse>.Success(new StartDateChangeResponse(
            await responses.ProcessAsync(process, cancellationToken), busy));
    }
}
