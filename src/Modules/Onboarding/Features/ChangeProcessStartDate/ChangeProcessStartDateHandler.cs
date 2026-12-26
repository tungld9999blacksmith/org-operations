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

namespace HRM.Onboarding.Features.ChangeProcessStartDate;

internal sealed class ChangeProcessStartDateHandler(
    IProcessRepository processes,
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

        await unitOfWork.SaveChangesAsync(cancellationToken);

        // Busy assignees (BusyAssignees) need the availability calendar from Sprint 3; currently returns an empty list.
        return Result<StartDateChangeResponse>.Success(new StartDateChangeResponse(
            ProcessMapper.ToDetail(process, schedule, now),
            []));
    }
}
