using FluentValidation;
using HRM.Platform.Abstractions.Persistence;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace HRM.Platform.Infrastructure.Errors;

/// <summary>
/// Maps exceptions to Problem Details (application/problem+json) with <c>errorCode</c> and <c>traceId</c>
/// per <c>api/README.md</c>. Internal details are not returned for 500 errors.
/// </summary>
internal sealed class HrmExceptionHandler(ILogger<HrmExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var problem = exception switch
        {
            ValidationException validation => Build(
                StatusCodes.Status400BadRequest, "Invalid data", "validation", "VALIDATION_FAILED",
                "Check the fields with errors and submit again.", httpContext,
                validation.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())),

            ConcurrencyException => Build(
                StatusCodes.Status409Conflict, "The data has changed", "conflict", "BUSINESS_CONFLICT",
                "Someone else has updated the data. Reload the page and try again.", httpContext),

            BadHttpRequestException bad => Build(
                StatusCodes.Status400BadRequest, "Invalid request", "validation", "VALIDATION_FAILED",
                bad.Message, httpContext),

            _ => LogAndBuildInternal(exception, httpContext),
        };

        httpContext.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;
        await httpContext.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json", cancellationToken: cancellationToken);
        return true;
    }

    private ProblemDetails LogAndBuildInternal(Exception exception, HttpContext httpContext)
    {
        logger.LogError(exception, "Unhandled error when calling {Path}", httpContext.Request.Path);
        return Build(
            StatusCodes.Status500InternalServerError, "System error", "internal", "INTERNAL_SERVER_ERROR",
            "System error. Send the traceId to an administrator to look it up.", httpContext);
    }

    private static ProblemDetails Build(
        int status, string title, string kind, string errorCode, string detail, HttpContext httpContext,
        IDictionary<string, string[]>? errors = null)
    {
        var problem = new ProblemDetails
        {
            Type = $"https://hrm.example/problems/{kind}",
            Title = title,
            Status = status,
            Detail = detail,
        };
        problem.Extensions["errorCode"] = errorCode;
        problem.Extensions["traceId"] = httpContext.TraceIdentifier;
        if (errors is not null)
        {
            problem.Extensions["errors"] = errors;
        }

        return problem;
    }
}
