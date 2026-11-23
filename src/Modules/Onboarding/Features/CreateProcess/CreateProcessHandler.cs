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
            return Result<ProcessDetailResponse>.Failure(ErrorCodes.AccessDenied, OnboardingAccess.Denied("tạo process"));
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

        return Result<ProcessDetailResponse>.Success(ProcessMapper.ToDetail(process, schedule, now));
    }

    /// <summary>Mã <c>PRC-yymm-nnn</c>; số thứ tự là số process cùng tháng cộng 1. Ràng buộc unique chặn trùng khi tranh chấp.</summary>
    private async Task<string> NextCodeAsync(DateOnly today, CancellationToken cancellationToken)
    {
        var prefix = $"PRC-{today:yyMM}-";
        var count = await processes.CountByCodePrefixAsync(prefix, cancellationToken);
        return prefix + (count + 1).ToString("000", CultureInfo.InvariantCulture);
    }
}
