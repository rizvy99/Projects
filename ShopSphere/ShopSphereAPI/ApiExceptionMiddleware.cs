using System.Data.Common;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ShopSphereAPI;

public class ApiExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ApiExceptionMiddleware> _logger;

    public ApiExceptionMiddleware(
        RequestDelegate next,
        ILogger<ApiExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try { await _next(context); }
        catch (Exception exception)
        {
            int status;
            string title;

            if (ContainsDatabaseException(exception))
            {
                status = StatusCodes.Status503ServiceUnavailable;
                title = "The database is temporarily unavailable";
            }
            else if (exception is KeyNotFoundException)
            {
                status = StatusCodes.Status404NotFound;
                title = "Resource not found";
            }
            else if (exception is ArgumentException)
            {
                status = StatusCodes.Status400BadRequest;
                title = "Invalid request";
            }
            else if (exception is InvalidOperationException)
            {
                status = StatusCodes.Status409Conflict;
                title = "Request conflicts with the current state";
            }
            else if (exception is DbUpdateException)
            {
                status = StatusCodes.Status409Conflict;
                title = "The data conflicts with an existing record";
            }
            else
            {
                status = StatusCodes.Status500InternalServerError;
                title = "An unexpected error occurred";
            }

            if (status >= 500)
            {
                _logger.LogError(exception, "Unhandled API exception for {Path}", context.Request.Path);
            }
            else
            {
                _logger.LogInformation(exception, "API request rejected for {Path}", context.Request.Path);
            }
            if (context.Response.HasStarted) throw;
            context.Response.Clear();
            context.Response.StatusCode = status;
            context.Response.ContentType = "application/problem+json";
            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = status >= StatusCodes.Status500InternalServerError ? null : exception.Message,
                Instance = context.Request.Path
            };
            await context.Response.WriteAsync(JsonSerializer.Serialize(problem, new JsonSerializerOptions(JsonSerializerDefaults.Web)));
        }
    }

    private static bool ContainsDatabaseException(Exception exception)
    {
        Exception? current = exception;
        while (current != null)
        {
            if (current is DbException)
            {
                return true;
            }

            current = current.InnerException;
        }

        return false;
    }
}



