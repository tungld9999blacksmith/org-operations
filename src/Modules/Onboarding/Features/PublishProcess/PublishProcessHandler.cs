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

namespace HRM.Onboarding.Features.PublishProcess;

internal sealed class PublishProcessHandler(
    IProcessRepository processes,
    StepTickets stepTickets,
    IAuditLog audit,
    ResponseBuilder responses,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IClock clock,
    WorkSchedule schedule)
    : IRequestHandler<PublishProcessCommand, Result<ProcessDetailResponse>>
{
    public async Task<Result<ProcessDetailResponse>> Handle(PublishProcessCommand request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanManage(currentUser))
        {
            return Result<ProcessDetailResponse>.Failure(ErrorCodes.AccessDenied, OnboardingAccess.Denied("publish a process"));
        }

        var process = await processes.FindAsync(request.ProcessId, cancellationToken);
        if (process is null)
        {
            return Result<ProcessDetailResponse>.Failure(ErrorCodes.ResourceNotFound, OnboardingErrors.ProcessNotFound(request.ProcessId));
        }

        if (!process.IsDraft)
        {
            return Result<ProcessDetailResponse>.Failure(ErrorCodes.BusinessConflict,
                new Error(ErrorCodes.BusinessConflict, "The process has already been published.", $"process:{process.Id}"));
        }

        // BR-ONB-16: list every violation in one response (422 + violations[]).
        var violations = process.PublishViolations();
        if (violations.Count > 0)
        {
            return Result<ProcessDetailResponse>.Failure(ErrorCodes.PublishValidationFailed, violations.ToArray());
        }

        // BR-ONB-01: a person can have only one open case. Check before changing status.
        var conflicts = await processes.FindOpenCaseConflictsAsync(process.ActiveEmails(), process.Id, cancellationToken);
        if (conflicts.Count > 0)
        {
            var first = conflicts[0];
            return Result<ProcessDetailResponse>.Failure(ErrorCodes.CaseAlreadyOpen,
                new Error(ErrorCodes.CaseAlreadyOpen,
                    $"{first.Email} already has an open case in {first.ProcessCode}.",
                    "email"));
        }

        var now = clock.UtcNow;
        var published = process.Publish(
            schedule, currentUser.UserId, now, await processes.NextPortalUserIdsAsync(process.ActivePeople.Count, cancellationToken));
        if (published.IsFailure)
        {
            return OnboardingErrors.Forward<ProcessDetailResponse>(published);
        }

        // AC-UC-ONB-13: steps whose ticket HR has not written yet get the default one, with the value of each person.
        foreach (var step in process.ActiveSteps.Where(s => s is { CreatesTicket: true, HasOwner: true, OwnerStatus: StepOwnerStatus.None }))
        {
            await stepTickets.SendDefaultAsync(process, step, cancellationToken);
        }

        foreach (var person in process.ActivePeople)
        {
            audit.Add("CASE_CREATED", "process_person", person.Id, process.Code);
        }

        audit.Add("PROCESS_PUBLISHED", "process", process.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<ProcessDetailResponse>.Success(await responses.ProcessAsync(process, cancellationToken));
    }
}
