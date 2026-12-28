using HRM.Onboarding.Common;
using HRM.Onboarding.Common.Mappers;
using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Domain.Repositories;
using HRM.Platform.Abstractions.Persistence;
using HRM.Platform.Abstractions.Security;
using HRM.Platform.Abstractions.Time;
using HRM.SharedKernel;
using MediatR;

using System.Globalization;
using HRM.Assets.Interfaces;
using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Features.RemoveProcessPerson;

internal sealed class RemoveProcessPersonHandler(
    IProcessRepository processes,
    IExecutionTickets tickets,
    IAssetLedger assets,
    IAuditLog audit,
    ResponseBuilder responses,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IClock clock,
    WorkSchedule schedule)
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

        var now = clock.UtcNow;
        var onboardingCase = process.CaseOf(request.PersonId);
        var issued = onboardingCase is null
            ? []
            : await assets.GetOpenAsync(AssetHolder.OnboardingPerson(request.PersonId), cancellationToken);
        var removed = process.RemovePerson(request.PersonId, request.Reason, currentUser.UserId, now, hasIssuedAssets: issued.Count > 0);
        if (removed.IsFailure)
        {
            return OnboardingErrors.Forward<ProcessPersonResponse>(removed);
        }

        await tickets.RemovePersonAsync(StepTickets.Modules, process.Id, request.PersonId, "The new hire was removed from the process.", cancellationToken);
        if (issued.Count > 0)
        {
            await CreateRecoveryTicketsAsync(process, onboardingCase!, removed.Value, issued, now, cancellationToken);
        }

        audit.Add("PERSON_REMOVED", "process_person", request.PersonId, process.Code);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<ProcessPersonResponse>.Success(await responses.PersonAsync(process, removed.Value, cancellationToken));
    }

    /// <summary>One recovery ticket for each issued asset, sent to the side that issued it (BR-ONB-12).</summary>
    private async Task CreateRecoveryTicketsAsync(
        OnboardingProcess process, OnboardingCase onboardingCase, ProcessPerson person, IReadOnlyList<IssuedAsset> issued, DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var sources = (await tickets.ListByProcessAsync(StepTickets.Modules, process.Id, cancellationToken)).ToDictionary(t => t.Id);
        // Proposed deadline, not confirmed by HR: the next working day.
        var due = WorkingDays.Add(schedule.LocalDate(now), 1);
        foreach (var asset in issued)
        {
            // A dispatched ticket has a department and a person; the person who issued the asset takes it back.
            var source = sources.GetValueOrDefault(asset.SourceTicketId);
            var departmentId = source?.AssigneeId is null ? source?.DepartmentId : null;
            var assigneeId = source?.AssigneeId ?? (departmentId is null ? currentUser.UserId : null);
            await tickets.CreateAsync(new TicketRequest(
                StepTickets.RecoveryModule, onboardingCase.Id, process.Id, process.Name, TicketKind.Recovery,
                $"Recover {asset.AssetCode} from {person.FullName}",
                $"The onboarding of {person.FullName} was cancelled. Take back {asset.AssetKind} {asset.AssetCode}, then complete this ticket.",
                DescriptionSource.Template, null, assigneeId, departmentId,
                WorkingDays.ToUtc(due, schedule.DefaultDeadline, schedule.Zone), null,
                $"Before {schedule.DefaultDeadline.ToString("HH:mm", CultureInfo.InvariantCulture)} {due.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)}",
                null, [new TicketPersonRequest(person.Id, person.FullName, person.JobTitle, asset.AssetCode)]), cancellationToken);
        }
    }
}
