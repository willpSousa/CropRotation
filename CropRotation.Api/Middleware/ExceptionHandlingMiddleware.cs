using System.Net;
using System.Text.Json;
using CropRotation.Domain.Exceptions;
using FluentValidation;

namespace CropRotation.Api.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title, errors) = exception switch
        {
            ValidationException vex => (
                HttpStatusCode.BadRequest,
                "Validation failed",
                vex.Errors.Select(e => e.ErrorMessage).ToArray()),

            DomainException dex => (
                HttpStatusCode.UnprocessableEntity,
                "Domain rule violation",
                new[] { dex.Message }),

            KeyNotFoundException => (
                HttpStatusCode.NotFound,
                "Resource not found",
                new[] { exception.Message }),

            _ => (
                HttpStatusCode.InternalServerError,
                "An unexpected error occurred",
                new[] { exception.Message })
        };

        logger.LogError(exception, "Handled exception: {Title}", title);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = new
        {
            type = title,
            status = (int)statusCode,
            errors,
            traceId = context.TraceIdentifier
        };

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(response, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
    }
}
