using HRM.Onboarding.Common.Email;

namespace HRM.Onboarding.Features.SendMail;

internal sealed class SendMailHandler(
    CaseAccess access, ICaseRecordRepository records, IProcessRecordRepository library, IOutbox outbox, IAuditLog audit, IUnitOfWork unitOfWork,
    ICurrentUser user, IClock clock)
    : IRequestHandler<SendMailCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(SendMailCommand request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanManage(user))
        {
            return Fail.Denied<bool>("Only HR Onboarding can send mails.");
        }

        var context = await access.LoadAsync(request.CaseId, cancellationToken);
        if (context.IsFailure)
        {
            return OnboardingErrors.Forward<bool>(context);
        }

        var (process, onboardingCase, _, _) = context.Value;
        if (!onboardingCase.IsActive)
        {
            return Fail.Conflict<bool>("The case is closed or being cancelled.", $"case:{onboardingCase.Id}");
        }

        if (request.TemplateId is null || MailTemplates.NeedsFirstDayInfo(request.TemplateId.Value))
        {
            var gaps = MailComposer.FirstDayGaps(process);
            if (gaps.Count > 0)
            {
                return Result<bool>.Failure(ErrorCodes.MissingFirstDayInfo, gaps.ToArray());
            }
        }

        var now = clock.UtcNow;
        var recipients = request.To.Select(a => a.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var mail = new OnboardingMail(
            onboardingCase.Id, request.TemplateId, recipients, request.Subject, request.Body, request.AiGenerated, user.UserId, now);
        records.Add(mail);
        library.Add(LibraryItem.Export(process.Id, "MAIL", mail.Subject, $"case:{onboardingCase.Id}", mail.Body, mail.AiGenerated, user.UserId, now));
        audit.Add("MAIL_QUEUED", "case", onboardingCase.Id);
        outbox.Add(new OnboardingMailQueued(mail.Key, now));
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }
}
