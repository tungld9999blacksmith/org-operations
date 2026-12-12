using System.Diagnostics;
using HRM.Onboarding.Domain;
using HRM.SharedKernel;
using Microsoft.AspNetCore.Http;

namespace HRM.Onboarding.Common;

/// <summary>
/// Maps <see cref="Result"/> to HTTP: <c>errorCode</c> → status, Problem Details (application/problem+json).
/// BR-ONB-16 violations come with <c>violations[]</c> (rule, target, message), per <c>api/README.md</c>.
/// </summary>
internal static class ResultHttpExtensions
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

        if (code == ErrorCodes.PublishValidationFailed)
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
        ErrorCodes.ValidationFailed => (StatusCodes.Status400BadRequest, "Dữ liệu không hợp lệ"),
        ErrorCodes.AuthInvalidCredentials => (StatusCodes.Status401Unauthorized, "Chưa đăng nhập"),
        ErrorCodes.AccessDenied => (StatusCodes.Status403Forbidden, "Không đủ quyền"),
        ErrorCodes.ResourceNotFound => (StatusCodes.Status404NotFound, "Không tìm thấy"),
        ErrorCodes.BusinessConflict => (StatusCodes.Status409Conflict, "Trạng thái không cho phép thao tác"),
        ErrorCodes.CaseAlreadyOpen => (StatusCodes.Status409Conflict, "Người mới đã có hồ sơ mở"),
        ErrorCodes.AssigneeBusy => (StatusCodes.Status409Conflict, "Người được giao đang bận"),
        ErrorCodes.TicketAlreadyClosed => (StatusCodes.Status409Conflict, "Ticket đã đóng"),
        ErrorCodes.PublishValidationFailed => (StatusCodes.Status422UnprocessableEntity, "Process chưa đủ điều kiện phát hành"),
        ErrorCodes.InternalServerError => (StatusCodes.Status500InternalServerError, "Lỗi hệ thống"),
        _ => (StatusCodes.Status422UnprocessableEntity, "Không thể thực hiện"),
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
