using System.Text.Json;

namespace HRM.Offboarding.Features.RecordExitInterview;

internal sealed class RecordExitInterviewHandler(
    CaseScope scope, IRecordRepository records, AnswerCipher cipher, IAuditLog audit, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock)
    : IRequestHandler<RecordExitInterviewCommand, Result<ExitInterviewStatusResponse>>
{
    private static readonly string[] Roles = [OffboardingRoles.OfbHr, OffboardingRoles.Leaver];

    public async Task<Result<ExitInterviewStatusResponse>> Handle(RecordExitInterviewCommand request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadLeaverAsync(request.LeaverId, Roles, (v, l) => v.IsHr || v.Self?.Id == l.Id, cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<ExitInterviewStatusResponse>(loaded);
        }

        var (process, leaver, viewer) = loaded.Value;
        if (!process.AcceptsWork)
        {
            return Fail.Conflict<ExitInterviewStatusResponse>("The case is not running.");
        }

        if ((await records.ListAsync<ExitInterview>([leaver.Id], cancellationToken)).Count > 0)
        {
            return Fail.Conflict<ExitInterviewStatusResponse>("The exit interview is already recorded.");
        }

        byte[]? answers = null;
        if (request.Body.Answers is { Count: > 0 } given)
        {
            if (!cipher.IsConfigured)
            {
                return Fail.Conflict<ExitInterviewStatusResponse>(
                    "Answers cannot be stored safely yet. Ask an administrator to set the encryption key for exit interviews.");
            }

            answers = cipher.Encrypt(JsonSerializer.SerializeToUtf8Bytes(given));
        }

        var interview = new ExitInterview(leaver, request.Body.Status, answers, request.Body.ReasonCodes ?? [], user.UserId, clock.UtcNow);
        records.Add(interview);
        audit.Add("EXIT_INTERVIEW_RECORDED", "offboarding_leaver", leaver.Id, onBehalf: viewer.Self?.Id != leaver.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(new ExitInterviewStatusResponse(interview.Result, interview.RecordedAt));
    }
}
