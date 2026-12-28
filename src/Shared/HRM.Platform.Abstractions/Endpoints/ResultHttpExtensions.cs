using System.Diagnostics;
using HRM.SharedKernel;
using Microsoft.AspNetCore.Http;

namespace HRM.Platform.Abstractions.Endpoints;

/// <summary>
/// Maps <see cref="Result"/> to HTTP: <c>errorCode</c> → status, Problem Details (application/problem+json).
/// Business-rule failures (422) come with <c>violations[]</c> (rule, target, message), per <c>api/README.md</c>.
/// </summary>
public static class ResultHttpExtensions
{
    public static IResult ToHttpResult<T>(this Result<T> result, Func<T, IResult> onSuccess) =>
        result.IsSuccess ? onSuccess(result.Value) : Failure(result);

    public static IResult ToHttpResult<T>(this Result<T> result) =>
        result.IsSuccess ? Results.Ok(result.Value) : Failure(result);

    public static IResult ToHttpResult(this Result result) =>
        result.IsSuccess ? Results.NoContent() : Failure(result);

    private static IResult Failure(Result result)
    {
        var code = result.ErrorCode ?? ErrorCodes.InternalServerError;
        var (status, title) = Describe(code);

        var extensions = new Dictionary<string, object?>
        {
            ["errorCode"] = code,
            ["traceId"] = Activity.Current?.TraceId.ToString(),
        };

        if (status == StatusCodes.Status422UnprocessableEntity)
        {
            extensions["violations"] = result.Errors
                .Select(e => new { rule = e.Code, target = e.Target, message = e.Message })
                .ToList();
        }
        else if (result.Errors.Any(e => e.Target is not null))
        {
            extensions["errors"] = result.Errors
                .Where(e => e.Target is not null)
                .GroupBy(e => e.Target!)
                .ToDictionary(g => g.Key, g => g.Select(e => e.Message).ToArray());
        }

        var detail = result.Errors.FirstOrDefault()?.Message ?? title;
        return Results.Problem(
            detail: detail,
            statusCode: status,
            title: title,
            type: $"https://hrm.example/problems/{Kind(status)}",
            extensions: extensions);
    }

    private static (int Status, string Title) Describe(string code) => code switch
    {
        ErrorCodes.ValidationFailed => (StatusCodes.Status400BadRequest, "Invalid data"),
        ErrorCodes.AuthInvalidCredentials => (StatusCodes.Status401Unauthorized, "Not signed in"),
        ErrorCodes.AccessDenied => (StatusCodes.Status403Forbidden, "Permission denied"),
        ErrorCodes.ResourceNotFound => (StatusCodes.Status404NotFound, "Not found"),
        ErrorCodes.BusinessConflict => (StatusCodes.Status409Conflict, "The current status does not allow this action"),
        ErrorCodes.CaseAlreadyOpen => (StatusCodes.Status409Conflict, "There is already an open case"),
        ErrorCodes.AssigneeBusy => (StatusCodes.Status409Conflict, "The assignee is busy"),
        ErrorCodes.TicketAlreadyClosed => (StatusCodes.Status409Conflict, "The ticket is closed"),
        ErrorCodes.PublishValidationFailed => (StatusCodes.Status422UnprocessableEntity, "The process is not ready to publish"),
        ErrorCodes.ConsentRequired => (StatusCodes.Status409Conflict, "Consent to data processing is required"),
        ErrorCodes.AssetCodeRequired => (StatusCodes.Status422UnprocessableEntity, "Asset code missing"),
        ErrorCodes.OutcomesOpen => (StatusCodes.Status422UnprocessableEntity, "Some outcomes are still open"),
        ErrorCodes.UnresolvedFlags => (StatusCodes.Status422UnprocessableEntity, "Some points must be resolved before accepting"),
        ErrorCodes.MissingFirstDayInfo => (StatusCodes.Status422UnprocessableEntity, "First-day information is missing"),
        ErrorCodes.CloseConditionsNotMet => (StatusCodes.Status422UnprocessableEntity, "The case does not meet the closing conditions"),
        ErrorCodes.NoticePeriodNotMet => (StatusCodes.Status422UnprocessableEntity, "Notice period not met"),
        ErrorCodes.HandoverItemsOpen => (StatusCodes.Status422UnprocessableEntity, "The handover is not complete"),
        ErrorCodes.ClearanceIncomplete => (StatusCodes.Status422UnprocessableEntity, "Some departments have not answered the clearance"),
        ErrorCodes.InternalServerError => (StatusCodes.Status500InternalServerError, "System error"),
        _ => (StatusCodes.Status422UnprocessableEntity, "The action could not be completed"),
    };

    private static string Kind(int status) => status switch
    {
        StatusCodes.Status400BadRequest => "validation",
        StatusCodes.Status401Unauthorized => "auth",
        StatusCodes.Status403Forbidden => "access",
        StatusCodes.Status404NotFound => "not-found",
        StatusCodes.Status409Conflict => "conflict",
        StatusCodes.Status422UnprocessableEntity => "business-rule",
        _ => "internal",
    };
}
