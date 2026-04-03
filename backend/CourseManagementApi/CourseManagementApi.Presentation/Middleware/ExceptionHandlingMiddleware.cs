using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace CourseManagementApi.Presentation.Middleware;

/// <summary>
/// Middleware for handling exceptions globally across the application.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExceptionHandlingMiddleware"/> class.
    /// </summary>
    /// <param name="next">The next middleware in the pipeline.</param>
    /// <param name="logger">The logger instance.</param>
    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// Invokes the middleware to handle exceptions.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    /// <summary>
    /// Handles the exception and writes an appropriate response.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    /// <param name="exception">The exception that occurred.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message) = exception switch
        {
            ArgumentException or ArgumentNullException => 
                ((int)HttpStatusCode.BadRequest, exception.Message),
            KeyNotFoundException => 
                ((int)HttpStatusCode.NotFound, exception.Message),
            UnauthorizedAccessException => 
                ((int)HttpStatusCode.Unauthorized, exception.Message),
            InvalidOperationException => 
                ((int)HttpStatusCode.Conflict, exception.Message),
            _ => 
                ((int)HttpStatusCode.InternalServerError, "An internal server error occurred.")
        };

        var traceId = context.TraceIdentifier;

        if (statusCode >= 400 && statusCode < 500)
        {
            _logger.LogWarning(
                exception,
                "Client error occurred. Status: {StatusCode}, TraceId: {TraceId}, Message: {Message}",
                statusCode,
                traceId,
                exception.Message);
        }
        else
        {
            _logger.LogError(
                exception,
                "Server error occurred. Status: {StatusCode}, TraceId: {TraceId}, Message: {Message}",
                statusCode,
                traceId,
                exception.Message);
        }

        var response = new
        {
            statusCode,
            message,
            traceId
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(jsonResponse);
    }
}