using System.Globalization;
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

namespace HRM.Onboarding.Features.CreateProcess;

internal sealed class CreateProcessHandler(
    IProcessRepository processes,
    ITemplateRepository templates,
    ResponseBuilder responses,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IClock clock,
    WorkSchedule schedule)
    : IRequestHandler<CreateProcessCommand, Result<ProcessDetailResponse>>
{
    public async Task<Result<ProcessDetailResponse>> Handle(CreateProcessCommand request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanManage(currentUser))
        {
            return Result<ProcessDetailResponse>.Failure(ErrorCodes.AccessDenied, OnboardingAccess.Denied("create a process"));
        }

        var now = clock.UtcNow;
        var today = schedule.LocalDate(now);
        var code = await NextCodeAsync(today, cancellationToken);

        var created = OnboardingProcess.Create(code, request.Name, request.Type, request.StartDate, today, currentUser.UserId, now);
        if (created.IsFailure)
        {
            return OnboardingErrors.Forward<ProcessDetailResponse>(created);
        }

        var process = created.Value;
        if (request.TemplateId is { } templateId)
        {
            // BR-ONB-02: the version in force on the creation date (today), not on D0.
            var template = await templates.FindAsync(templateId, cancellationToken);
            var version = template?.EffectiveOn(today);
            if (version is null)
            {
                var message = template is null
                    ? $"Template not found: {templateId}. Select another template."
                    : $"Template \"{template.Name}\" has no version effective today. Select another template.";
                return Result<ProcessDetailResponse>.Failure(ErrorCodes.ValidationFailed,
                    new Error(ErrorCodes.ValidationFailed, message, "templateId"));
            }

            var applied = process.ApplyTemplate(templateId, version, schedule, currentUser.UserId, now);
            if (applied.IsFailure)
            {
                return OnboardingErrors.Forward<ProcessDetailResponse>(applied);
            }
        }

        if (request.People.Count > 0)
        {
            var added = process.AddPeople(request.People, currentUser.UserId, now);
            if (added.IsFailure)
            {
                return OnboardingErrors.Forward<ProcessDetailResponse>(added);
            }
        }

        await processes.AddAsync(process, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<ProcessDetailResponse>.Success(await responses.ProcessAsync(process, cancellationToken));
    }

    /// <summary>Code <c>PRC-yymm-nnn</c>; the sequence number is the number of processes in the same month plus 1. The unique constraint blocks duplicates under contention.</summary>
    private async Task<string> NextCodeAsync(DateOnly today, CancellationToken cancellationToken)
    {
        var prefix = $"PRC-{today:yyMM}-";
        var count = await processes.CountByCodePrefixAsync(prefix, cancellationToken);
        return prefix + (count + 1).ToString("000", CultureInfo.InvariantCulture);
    }
}
