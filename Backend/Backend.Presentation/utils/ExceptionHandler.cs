namespace Backend.Presentation;

using Backend.Bussiness;
using Microsoft.AspNetCore.Http;
using System;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    private readonly RequestDelegate _next = next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger = logger;

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred.");

            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        int statusCode = (int)HttpStatusCode.InternalServerError; // 500
        string message = "An unexpected error occurred.";

        // Customize based on exception type
        switch (exception)
        {
            case UnauthorizedAccessException:
                statusCode = (int)HttpStatusCode.Unauthorized; // 401
                message = exception.Message;
                break;

            case InvalidOperationException:
                statusCode = (int)HttpStatusCode.BadRequest; // 400
                message = exception.Message;
                break;

            case KeyNotFoundException:
                statusCode = (int)HttpStatusCode.NotFound; // 404
                message = exception.Message;
                break;
            case ForbiddenException:
                statusCode = (int)HttpStatusCode.Forbidden; // 403
                message = exception.Message;
                break;
        }

        var result = JsonSerializer.Serialize(new
        {
            StatusCode = statusCode,
            Message = message,
            // Optional: include exception details in development
            // Details = context.RequestServices.GetRequiredService<IWebHostEnvironment>().IsDevelopment() ? exception.ToString() : null
        });

        context.Response.StatusCode = statusCode;
        return context.Response.WriteAsync(result);
    }
}