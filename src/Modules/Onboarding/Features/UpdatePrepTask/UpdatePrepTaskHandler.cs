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

namespace HRM.Onboarding.Features.UpdatePrepTask;

internal sealed class UpdatePrepTaskHandler(
    IProcessRepository processes,
    CaseAccess access,
    ResponseBuilder responses,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IClock clock)
    : IRequestHandler<UpdatePrepTaskCommand, Result<PrepTaskResponse>>
{
    public async Task<Result<PrepTaskResponse>> Handle(UpdatePrepTaskCommand request, CancellationToken cancellationToken)
    {
        if (OnboardingRoles.Main(currentUser) is null or OnboardingRoles.Buddy)
        {
            return Result<PrepTaskResponse>.Failure(ErrorCodes.AccessDenied, OnboardingAccess.Denied("update prep tasks"));
        }

        var process = await processes.FindByPrepTaskAsync(request.PrepTaskId, cancellationToken);
        if (process is null)
        {
            return Result<PrepTaskResponse>.Failure(ErrorCodes.ResourceNotFound, OnboardingErrors.PrepTaskNotFound(request.PrepTaskId));
        }

        if (!OnboardingAccess.CanView(currentUser))
        {
            var task = process.PrepTasks.First(t => t.Id == request.PrepTaskId);
            if (!await IsAssigneeAsync(process, task, cancellationToken))
            {
                return Fail.Denied<PrepTaskResponse>("This prep task belongs to someone else.");
            }

            if (request.Patch is not { AssigneeType: null, AssigneeRef: null, NotApplicableReason: null, StepIdProvided: false })
            {
                return Fail.Denied<PrepTaskResponse>("Only HR can reassign a prep task or mark it as not applicable.");
            }
        }

        var now = clock.UtcNow;
        var updated = process.UpdatePrepTask(request.PrepTaskId, request.Patch, currentUser.UserId, now);
        if (updated.IsFailure)
        {
            return OnboardingErrors.Forward<PrepTaskResponse>(updated);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<PrepTaskResponse>.Success(await responses.PrepTaskAsync(process, updated.Value, cancellationToken));
    }

    private async Task<bool> IsAssigneeAsync(OnboardingProcess process, PrepTask task, CancellationToken cancellationToken)
    {
        var holder = CaseEvaluator.HolderOf(task, new ItemHolder(CaseEvaluator.RoleNewHire));
        if (holder.Role == CaseEvaluator.RoleNewHire)
        {
            return process.Cases.Any(c => c.IsActive && c.PortalUserId == currentUser.UserId);
        }

        return holder.UserId == currentUser.UserId
               || (holder.DepartmentId is { } departmentId && await access.MyDepartmentAsync(cancellationToken) == departmentId);
    }
}
