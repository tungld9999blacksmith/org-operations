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

namespace HRM.Onboarding.Features.AddProcessPeople;

internal sealed class AddProcessPeopleHandler(
    IProcessRepository processes,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IClock clock)
    : IRequestHandler<AddProcessPeopleCommand, Result<PeopleImportResponse>>
{
    public async Task<Result<PeopleImportResponse>> Handle(AddProcessPeopleCommand request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanManage(currentUser))
        {
            return Result<PeopleImportResponse>.Failure(ErrorCodes.AccessDenied, OnboardingAccess.Denied("thêm người mới"));
        }

        var process = await processes.FindAsync(request.ProcessId, cancellationToken);
        if (process is null)
        {
            return Result<PeopleImportResponse>.Failure(ErrorCodes.ResourceNotFound, OnboardingErrors.ProcessNotFound(request.ProcessId));
        }

        var now = clock.UtcNow;
        var added = process.AddPeople(request.People, currentUser.UserId, now);
        if (added.IsFailure)
        {
            return OnboardingErrors.Forward<PeopleImportResponse>(added);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        // Import from documents/Excel (BR-DOC-02, lowConfidenceFields, skipped) belongs to the data-entry sprint; currently always empty.
        return Result<PeopleImportResponse>.Success(new PeopleImportResponse(
            added.Value.Select(ProcessMapper.ToPerson).ToList(),
            [],
            []));
    }
}
