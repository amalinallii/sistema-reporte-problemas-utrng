using System.Net;
using System.Text.Json;
using Api.Common.Errors;
using Microsoft.EntityFrameworkCore;

namespace Api.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions jsonOptions = new(JsonSerializerDefaults.Web);

    private readonly RequestDelegate next;
    private readonly ILogger<ExceptionHandlingMiddleware> logger;
    private readonly IHostEnvironment environment;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        this.next = next;
        this.logger = logger;
        this.environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            await HandleAsync(context, exception);
        }
    }

    private async Task HandleAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message) = Map(context, exception);

        if (statusCode == HttpStatusCode.InternalServerError)
        {
            logger.LogError(
                exception,
                "Unhandled exception processing {Method} {Path}",
                context.Request.Method,
                context.Request.Path);
        }
        else
        {
            logger.LogWarning(
                exception,
                "Request {Method} {Path} failed with {StatusCode}",
                context.Request.Method,
                context.Request.Path,
                (int)statusCode);
        }

        var response = new ErrorResponse
        {
            StatusCode = (int)statusCode,
            Message = message,
            TraceId = context.TraceIdentifier
        };

        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsync(JsonSerializer.Serialize(response, jsonOptions), context.RequestAborted);
    }

    private (HttpStatusCode StatusCode, string Message) Map(HttpContext context, Exception exception)
    {
        if (exception is ApiException apiException)
        {
            return (apiException.StatusCode, apiException.Message);
        }

        return exception switch
        {
            BadHttpRequestException => (HttpStatusCode.BadRequest, ErrorMessages.BadRequest),
            TaskCanceledException when context.RequestAborted.IsCancellationRequested
                => (HttpStatusCode.BadRequest, ErrorMessages.BadRequest),
            TaskCanceledException => (HttpStatusCode.RequestTimeout, ErrorMessages.Timeout),
            OperationCanceledException when context.RequestAborted.IsCancellationRequested
                => (HttpStatusCode.BadRequest, ErrorMessages.BadRequest),
            DbUpdateConcurrencyException => (HttpStatusCode.Conflict, ErrorMessages.Conflict),
            DbUpdateException => (HttpStatusCode.Conflict, ErrorMessages.Conflict),
            _ => (HttpStatusCode.InternalServerError, ErrorMessages.InternalServerError)
        };
    }
}
