using System.Net;
using System.Text.Json;
using FluentValidation;

namespace RealTimeOrderNotification.API.Middleware;

/// <summary>
/// Global exception handler that returns consistent error responses.
/// </summary>
public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

    public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, message) = exception switch
        {
            ValidationException validationEx => (
                HttpStatusCode.BadRequest,
                (object)new
                {
                    Error = "Validation failed",
                    Details = validationEx.Errors.Select(e => new { e.PropertyName, e.ErrorMessage })
                }),
            KeyNotFoundException => (
                HttpStatusCode.NotFound,
                (object)new { Error = exception.Message }),
            InvalidOperationException => (
                HttpStatusCode.BadRequest,
                (object)new { Error = exception.Message }),
            _ => (
                HttpStatusCode.InternalServerError,
                (object)new { Error = "An unexpected error occurred." })
        };

        context.Response.StatusCode = (int)statusCode;
        await context.Response.WriteAsync(
            JsonSerializer.Serialize(message, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
    }
}
