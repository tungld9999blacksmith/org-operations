using HRM.Onboarding.Common.Email;

namespace HRM.Onboarding.Features.CreateMailDraft;

internal sealed class CreateMailDraftHandler(CaseAccess access, MailComposer composer, ICurrentUser user)
    : IRequestHandler<CreateMailDraftCommand, Result<MailDraftResponse>>
{
    public async Task<Result<MailDraftResponse>> Handle(CreateMailDraftCommand request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanManage(user))
        {
            return Fail.Denied<MailDraftResponse>("Only HR Onboarding can write mails.");
        }

        var context = await access.LoadAsync(request.CaseId, cancellationToken);
        if (context.IsFailure)
        {
            return OnboardingErrors.Forward<MailDraftResponse>(context);
        }

        var missing = MailTemplates.NeedsFirstDayInfo(request.TemplateId) ? MailComposer.FirstDayGaps(context.Value.Process) : [];
        var (subject, body, aiGenerated) = await composer.ComposeAsync(context.Value, request.TemplateId, request.AiTone, cancellationToken);
        return Result<MailDraftResponse>.Success(new MailDraftResponse(subject, body, aiGenerated, missing.Select(m => m.Message).ToList()));
    }
}
