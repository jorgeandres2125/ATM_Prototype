using System.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Atm.Api.Enums;
using Atm.Application.Exceptions;
using Atm.Domain.Exceptions;

namespace Atm.Api.Middlewares;

/// <summary>
/// The single place that turns exceptions into ProblemDetails (RFC 9457) and logs them. Every exception gets an
/// incident id that appears both in the response and in the structured log entry (stored as JSON by Serilog) together
/// with the exception, its stack trace, the trace id and the request. Responses carry a stable code, a title and a
/// detail: the violated rule for business errors, a short explanation otherwise. Decisions are made by exception type,
/// never by message, and unexpected errors never expose internal details.
/// </summary>
internal class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public const string CodeKey = "code";
    public const string IncidentIdKey = "incidentId";
    public const string TraceIdKey = "traceId";

    private const int ClientClosedRequest = 499;
    private const string LogTemplate =
        "Incident {IncidentId}: {ErrorCode} ({StatusCode}) on {RequestMethod} {RequestPath}, trace {TraceId}. {ErrorDetail}";

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var incidentId = Guid.CreateVersion7();
        var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;

        if (httpContext.RequestAborted.IsCancellationRequested)
        {
            Log(LogLevel.Information, exception, incidentId, ErrorCodeEnum.RequestCancelled, ClientClosedRequest, httpContext, traceId, "The client closed the request.");
            httpContext.Response.StatusCode = ClientClosedRequest;
            return true;
        }

        var (problem, code) = ToProblem(exception);
        problem.Instance = httpContext.Request.Path;
        problem.Extensions[CodeKey] = code.ToString();
        problem.Extensions[IncidentIdKey] = incidentId;
        problem.Extensions[TraceIdKey] = traceId;

        var level = problem.Status >= StatusCodes.Status500InternalServerError ? LogLevel.Error : LogLevel.Warning;
        Log(level, exception, incidentId, code, problem.Status!.Value, httpContext, traceId, problem.Detail);

        httpContext.Response.StatusCode = problem.Status.Value;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception,
        });
    }

    public static void CompleteProblem(ProblemDetailsContext context)
    {
        var problem = context.ProblemDetails;
        if (problem.Extensions.ContainsKey(IncidentIdKey))
        {
            return;
        }

        var httpContext = context.HttpContext;
        var status = problem.Status ?? httpContext.Response.StatusCode;
        var incidentId = Guid.CreateVersion7();
        var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;
        var code = CodeForStatus(status);

        problem.Detail ??= DetailForStatus(status);
        problem.Extensions[CodeKey] = code.ToString();
        problem.Extensions[IncidentIdKey] = incidentId;
        problem.Extensions[TraceIdKey] = traceId;

        httpContext.RequestServices.GetRequiredService<ILogger<GlobalExceptionHandler>>().Log(
            LogLevel.Warning,
            LogTemplate,
            incidentId,
            code,
            status,
            httpContext.Request.Method,
            httpContext.Request.Path.Value,
            traceId,
            problem.Detail);
    }

    private static ErrorCodeEnum CodeForStatus(int status) => status switch
    {
        StatusCodes.Status400BadRequest => ErrorCodeEnum.ValidationFailed,
        StatusCodes.Status404NotFound => ErrorCodeEnum.NotFound,
        StatusCodes.Status409Conflict => ErrorCodeEnum.Conflict,
        >= StatusCodes.Status500InternalServerError => ErrorCodeEnum.InternalError,
        _ => ErrorCodeEnum.RequestFailed,
    };

    private static string DetailForStatus(int status) => status switch
    {
        StatusCodes.Status400BadRequest => "The request body or parameters are not in a valid format.",
        StatusCodes.Status404NotFound => "The requested resource does not exist.",
        StatusCodes.Status405MethodNotAllowed => "This HTTP method is not allowed on this resource.",
        StatusCodes.Status415UnsupportedMediaType => "Send the request body as application/json.",
        >= StatusCodes.Status500InternalServerError => UnexpectedErrorDetail,
        _ => "The request could not be processed.",
    };

    private const string UnexpectedErrorDetail =
        "An unexpected error occurred. Try again later, and quote the incident ID if the problem persists.";

    private static (ProblemDetails Problem, ErrorCodeEnum Code) ToProblem(Exception exception) => exception switch
    {
        RequestValidationException validation => (ValidationProblem(validation.Errors), ErrorCodeEnum.ValidationFailed),
        DomainValidationException domainValidation => (
            ValidationProblem(new Dictionary<string, string[]> { [domainValidation.PropertyName] = [domainValidation.Message] }),
            ErrorCodeEnum.ValidationFailed),
        NotFoundException notFound => (Problem(StatusCodes.Status404NotFound, "Resource not found", notFound.Message), ErrorCodeEnum.NotFound),
        InsufficientFundsException insufficientFunds => (
            Problem(StatusCodes.Status422UnprocessableEntity, "Insufficient funds", insufficientFunds.Message),
            ErrorCodeEnum.InsufficientFunds),
        InvalidTransferException invalidTransfer => (
            Problem(StatusCodes.Status422UnprocessableEntity, "Invalid transfer", invalidTransfer.Message),
            ErrorCodeEnum.InvalidTransfer),
        ConflictException conflict => (Problem(StatusCodes.Status409Conflict, "Conflict", conflict.Message), ErrorCodeEnum.Conflict),
        _ => (Problem(StatusCodes.Status500InternalServerError, "Internal server error", UnexpectedErrorDetail), ErrorCodeEnum.InternalError),
    };

    private void Log(
        LogLevel level,
        Exception exception,
        Guid incidentId,
        ErrorCodeEnum code,
        int status,
        HttpContext httpContext,
        string traceId,
        string? detail) =>
        logger.Log(
            level,
            exception,
            LogTemplate,
            incidentId,
            code,
            status,
            httpContext.Request.Method,
            httpContext.Request.Path.Value,
            traceId,
            detail);

    private static ProblemDetails Problem(int status, string title, string detail) =>
        new() { Status = status, Title = title, Detail = detail };

    private static ValidationProblemDetails ValidationProblem(IReadOnlyDictionary<string, string[]> errors) =>
        new(errors.ToDictionary(error => JsonNamingPolicy.CamelCase.ConvertName(error.Key), error => error.Value))
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Validation failed",
            Detail = "One or more values break a rule. Each field lists what to fix.",
        };
}
