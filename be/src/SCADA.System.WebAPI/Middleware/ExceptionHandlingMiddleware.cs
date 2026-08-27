using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace SCADA.System.WebAPI.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
            _logger.LogError(ex, "An unhandled exception occurred.");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title, errors) = exception switch
        {
            Application.Common.Exceptions.ValidationException validationEx =>
                (HttpStatusCode.BadRequest, "Validation Error", validationEx.Errors),
            Domain.Exceptions.NotFoundException notFoundEx =>
                (HttpStatusCode.NotFound, "Not Found", new Dictionary<string, string[]> { { "NotFound", new[] { notFoundEx.Message } } }),
            Domain.Exceptions.BusinessException businessEx =>
                (HttpStatusCode.BadRequest, "Business Error", new Dictionary<string, string[]> { { "Business", new[] { businessEx.Message } } }),
            _ =>
                (HttpStatusCode.InternalServerError, "Internal Server Error", new Dictionary<string, string[]> { { "Error", new[] { "An unexpected error occurred." } } })
        };

        var problemDetails = new ProblemDetails
        {
            Status = (int)statusCode,
            Title = title,
            Type = $"https://httpstatuses.com/{(int)statusCode}",
            Instance = context.Request.Path
        };

        if (errors.Any())
        {
            problemDetails.Extensions["errors"] = errors;
        }

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)statusCode;

        await context.Response.WriteAsync(JsonSerializer.Serialize(problemDetails, options));
    }
}
