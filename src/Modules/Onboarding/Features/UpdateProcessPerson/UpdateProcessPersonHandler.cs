using HRM.Onboarding.Common;
using HRM.Onboarding.Common.Mappers;
using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Domain.Repositories;
using HRM.Platform.Abstractions.Persistence;
using HRM.Platform.Abstractions.Security;
using HRM.Platform.Abstractions.Time;
using HRM.SharedKernel;
using MediatR;

namespace HRM.Onboarding.Features.UpdateProcessPerson;

internal sealed class UpdateProcessPersonHandler(
    IProcessRepository processes,
    ResponseBuilder responses,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IClock clock)
    : IRequestHandler<UpdateProcessPersonCommand, Result<ProcessPersonResponse>>
{
    public async Task<Result<ProcessPersonResponse>> Handle(UpdateProcessPersonCommand request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanView(currentUser))
        {
            return Result<ProcessPersonResponse>.Failure(ErrorCodes.AccessDenied, OnboardingAccess.Denied("edit new hires"));
        }

        var process = await processes.FindAsync(request.ProcessId, cancellationToken);
        if (process is null)
        {
            return Result<ProcessPersonResponse>.Failure(ErrorCodes.ResourceNotFound, OnboardingErrors.ProcessNotFound(request.ProcessId));
        }

        var updated = process.UpdatePerson(request.PersonId, request.Patch, currentUser.UserId, clock.UtcNow);
        if (updated.IsFailure)
        {
            return OnboardingErrors.Forward<ProcessPersonResponse>(updated);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<ProcessPersonResponse>.Success(await responses.PersonAsync(process, updated.Value, cancellationToken));
    }
}
