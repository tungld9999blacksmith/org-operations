using HRM.Onboarding.Common;
using HRM.Onboarding.Common.Mappers;
using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Domain;
using HRM.Onboarding.Domain.Repositories;
using HRM.Platform.Abstractions.Security;
using HRM.Platform.Abstractions.Time;
using HRM.SharedKernel;
using MediatR;

namespace HRM.Onboarding.Features.ListProcesses;

internal sealed class ListProcessesHandler(
    IProcessRepository processes,
    ICurrentUser currentUser,
    IClock clock)
    : IRequestHandler<ListProcessesQuery, Result<ProcessPageResponse>>
{
    public async Task<Result<ProcessPageResponse>> Handle(ListProcessesQuery request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanView(currentUser))
        {
            return Result<ProcessPageResponse>.Failure(ErrorCodes.AccessDenied, OnboardingAccess.Denied("xem danh sách process"));
        }

        ProcessStatus? status = null;
        if (request.Status is not null && ApiNames.TryParse<ProcessStatus>(request.Status, out var parsed))
        {
            status = parsed;
        }

        var query = new ProcessListQuery(status, request.TimeStatus == "OVERDUE", request.Page, request.PageSize);
        var page = await processes.ListAsync(query, clock.UtcNow, cancellationToken);

        var items = page.Items.Select(ProcessMapper.ToSummary).ToList();
        return Result<ProcessPageResponse>.Success(new ProcessPageResponse(
            items,
            ProcessMapper.ToPageMeta(request.Page, request.PageSize, page.TotalItems)));
    }
}
