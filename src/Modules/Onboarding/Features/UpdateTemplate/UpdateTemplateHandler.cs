using HRM.Onboarding.Common;
using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Domain.Repositories;
using HRM.Platform.Abstractions.Persistence;
using HRM.Platform.Abstractions.Security;
using HRM.Platform.Abstractions.Time;
using HRM.SharedKernel;
using MediatR;
using Microsoft.Extensions.Logging;

namespace HRM.Onboarding.Features.UpdateTemplate;

internal sealed class UpdateTemplateHandler(
    ITemplateRepository templates,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IClock clock,
    ILogger<UpdateTemplateHandler> logger)
    : IRequestHandler<UpdateTemplateCommand, Result<TemplateResponse>>
{
    public async Task<Result<TemplateResponse>> Handle(UpdateTemplateCommand request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanManage(currentUser))
        {
            return Result<TemplateResponse>.Failure(ErrorCodes.AccessDenied, OnboardingAccess.Denied("edit onboarding templates"));
        }

        var template = await templates.FindAsync(request.TemplateId, cancellationToken);
        if (template is null)
        {
            return Result<TemplateResponse>.Failure(ErrorCodes.ResourceNotFound, TemplateErrors.NotFound(request.TemplateId));
        }

        var draft = request.Draft;
        if (await templates.DuplicateExistsAsync(draft.Name, draft.PositionGroup, draft.EffectiveFrom, template.Id, cancellationToken))
        {
            return Result<TemplateResponse>.Failure(ErrorCodes.BusinessConflict, TemplateErrors.Duplicate(draft));
        }

        var added = template.AddVersion(draft, currentUser.UserId, clock.UtcNow);
        if (added.IsFailure)
        {
            return OnboardingErrors.Forward<TemplateResponse>(added);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        TemplateAudit.Versioned(logger, template.Id, template.VersionNo, template.EffectiveFrom, currentUser.UserId);
        return Result<TemplateResponse>.Success(TemplateResponse.From(template));
    }
}
