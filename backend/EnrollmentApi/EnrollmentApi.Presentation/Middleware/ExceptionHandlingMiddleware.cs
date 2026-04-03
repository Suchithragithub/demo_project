using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace EnrollmentApi.Presentation.Middleware;

/// <summary>
/// Middleware for handling exceptions globally across the EnrollmentApi application.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExceptionHandlingMiddleware"/> class.
    /// </summary>
    /// <param name="next">The next middleware in the pipeline.</param>
    /// <param name="logger">The logger instance for logging exceptions.</param>
    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// Invokes the middleware to handle exceptions during request processing.
    /// </summary>
    /// <param name="context">The HTTP context for the current request.</param>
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
    /// Handles the exception by logging it and writing an appropriate error response.
    /// </summary>
    /// <param name="context">The HTTP context for the current request.</param>
    /// <param name="exception">The exception that was thrown.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message) = GetStatusCodeAndMessage(exception);
        var traceId = context.TraceIdentifier;

        // Log the exception at appropriate level
        if (statusCode >= 500)
        {
            _logger.LogError(
                exception,
                "An unhandled exception occurred. TraceId: {TraceId}. Message: {Message}",
                traceId,
                exception.Message);
        }
        else
        {
            _logger.LogWarning(
                exception,
                "A client error occurred. TraceId: {TraceId}. StatusCode: {StatusCode}. Message: {Message}",
                traceId,
                statusCode,
                exception.Message);
        }

        // Prepare error response
        var errorResponse = new
        {
            statusCode = statusCode,
            message = message,
            traceId = traceId
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(errorResponse, jsonOptions));
    }

    /// <summary>
    /// Determines the appropriate HTTP status code and message based on the exception type.
    /// </summary>
    /// <param name="exception">The exception that was thrown.</param>
    /// <returns>A tuple containing the status code and error message.</returns>
    private static (int statusCode, string message) GetStatusCodeAndMessage(Exception exception)
    {
        return exception switch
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
                ((int)HttpStatusCode.InternalServerError, 
                 "An internal server error occurred. Please try again later.")
        };
    }
}