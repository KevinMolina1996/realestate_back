using System.Net;
using System.Text.Json;
using RealEstate.Application.Common.Errors;
using RealEstate.Application.Common.Responses;
using RealEstate.Domain.Exceptions;

namespace RealEstate.Api.Middleware;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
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
            _logger.LogError(ex, "Unhandled exception occurred.");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        var (statusCode, errorCode) = MapExceptionToError(ex);

        var errorResponse = ApiResponse<object>.Fail(errorCode, ex.Message);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        return context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse, options));
    }

    private static (HttpStatusCode statusCode, string errorCode) MapExceptionToError(Exception ex)
    {
        return ex switch
        {
            NotFoundException => (HttpStatusCode.NotFound, ErrorCodes.NotFound),
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, ErrorCodes.Unauthorized),
            ArgumentException => (HttpStatusCode.BadRequest, ErrorCodes.BadRequest),
            DomainException => (HttpStatusCode.BadRequest, ErrorCodes.DomainError),
            FluentValidation.ValidationException => 
                (HttpStatusCode.UnprocessableEntity, ErrorCodes.ValidationError),
            _ => (HttpStatusCode.InternalServerError, ErrorCodes.InternalError)
        };
    }
}
