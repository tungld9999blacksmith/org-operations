using HRM.Onboarding.Common;
using HRM.Onboarding.Common.Mappers;
using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Domain.Repositories;
using HRM.Platform.Abstractions.Security;
using HRM.SharedKernel;
using MediatR;

namespace HRM.Onboarding.Features.ListTemplates;

internal sealed class ListTemplatesHandler(ITemplateRepository templates, ICurrentUser currentUser)
    : IRequestHandler<ListTemplatesQuery, Result<TemplatePageResponse>>
{
    public async Task<Result<TemplatePageResponse>> Handle(ListTemplatesQuery request, CancellationToken cancellationToken)
    {
        // x-roles: [ONB_HR] for every template operation.
        if (!OnboardingAccess.CanManage(currentUser))
        {
            return Result<TemplatePageResponse>.Failure(ErrorCodes.AccessDenied, OnboardingAccess.Denied("view onboarding templates"));
        }

        var page = await templates.ListAsync(request.Page, request.PageSize, cancellationToken);
        var items = page.Items.Select(TemplateResponse.From).ToList();
        return Result<TemplatePageResponse>.Success(new TemplatePageResponse(
            items,
            ProcessMapper.ToPageMeta(request.Page, request.PageSize, page.TotalItems)));
    }
}
