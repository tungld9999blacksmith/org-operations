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

namespace HRM.Onboarding.Features.CreatePrepTask;

internal sealed class CreatePrepTaskHandler(
    IProcessRepository processes,
    ResponseBuilder responses,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IClock clock,
    WorkSchedule schedule)
    : IRequestHandler<CreatePrepTaskCommand, Result<PrepTaskResponse>>
{
    public async Task<Result<PrepTaskResponse>> Handle(CreatePrepTaskCommand request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanManage(currentUser))
        {
            return Result<PrepTaskResponse>.Failure(ErrorCodes.AccessDenied, OnboardingAccess.Denied("add prep tasks"));
        }

        var process = await processes.FindAsync(request.ProcessId, cancellationToken);
        if (process is null)
        {
            return Result<PrepTaskResponse>.Failure(ErrorCodes.ResourceNotFound, OnboardingErrors.ProcessNotFound(request.ProcessId));
        }

        var now = clock.UtcNow;
        var created = process.AddPrepTask(request.Draft, schedule, currentUser.UserId, now);
        if (created.IsFailure)
        {
            return OnboardingErrors.Forward<PrepTaskResponse>(created);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<PrepTaskResponse>.Success(await responses.PrepTaskAsync(process, created.Value, cancellationToken));
    }
}
