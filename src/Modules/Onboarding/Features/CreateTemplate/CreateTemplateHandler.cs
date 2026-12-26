using HRM.Onboarding.Common;
using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Domain;
using HRM.Onboarding.Domain.Repositories;
using HRM.Platform.Abstractions.Persistence;
using HRM.Platform.Abstractions.Security;
using HRM.Platform.Abstractions.Time;
using HRM.SharedKernel;
using MediatR;
using Microsoft.Extensions.Logging;

namespace HRM.Onboarding.Features.CreateTemplate;

internal sealed class CreateTemplateHandler(
    ITemplateRepository templates,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IClock clock,
    ILogger<CreateTemplateHandler> logger)
    : IRequestHandler<CreateTemplateCommand, Result<TemplateResponse>>
{
    public async Task<Result<TemplateResponse>> Handle(CreateTemplateCommand request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanManage(currentUser))
        {
            return Result<TemplateResponse>.Failure(ErrorCodes.AccessDenied, OnboardingAccess.Denied("create onboarding templates"));
        }

        var draft = request.Draft;
        if (await templates.DuplicateExistsAsync(draft.Name, draft.PositionGroup, draft.EffectiveFrom, null, cancellationToken))
        {
            return Result<TemplateResponse>.Failure(ErrorCodes.BusinessConflict, TemplateErrors.Duplicate(draft));
        }

        var created = OnboardingTemplate.Create(draft, currentUser.UserId, clock.UtcNow);
        if (created.IsFailure)
        {
            return OnboardingErrors.Forward<TemplateResponse>(created);
        }

        var template = created.Value;
        await templates.AddAsync(template, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        TemplateAudit.Versioned(logger, template.Id, template.VersionNo, template.EffectiveFrom, currentUser.UserId);
        return Result<TemplateResponse>.Success(TemplateResponse.From(template));
    }
}
