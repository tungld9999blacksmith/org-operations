using HRM.Onboarding.Common;
using HRM.Onboarding.Common.Mappers;
using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Domain.Repositories;
using HRM.Platform.Abstractions.Persistence;
using HRM.Platform.Abstractions.Security;
using HRM.Platform.Abstractions.Time;
using HRM.SharedKernel;
using MediatR;

namespace HRM.Onboarding.Features.RemoveProcessPerson;

internal sealed class RemoveProcessPersonHandler(
    IProcessRepository processes,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IClock clock)
    : IRequestHandler<RemoveProcessPersonCommand, Result<ProcessPersonResponse>>
{
    public async Task<Result<ProcessPersonResponse>> Handle(RemoveProcessPersonCommand request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanManage(currentUser))
        {
            return Result<ProcessPersonResponse>.Failure(ErrorCodes.AccessDenied, OnboardingAccess.Denied("remove new hires"));
        }

        var process = await processes.FindAsync(request.ProcessId, cancellationToken);
        if (process is null)
        {
            return Result<ProcessPersonResponse>.Failure(ErrorCodes.ResourceNotFound, OnboardingErrors.ProcessNotFound(request.ProcessId));
        }

        var removed = process.RemovePerson(request.PersonId, request.Reason, currentUser.UserId, clock.UtcNow);
        if (removed.IsFailure)
        {
            return OnboardingErrors.Forward<ProcessPersonResponse>(removed);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<ProcessPersonResponse>.Success(ProcessMapper.ToPerson(removed.Value));
    }
}
