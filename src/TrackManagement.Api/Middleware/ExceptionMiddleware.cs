using FluentValidation;
using TrackManagement.Application.Exceptions;

namespace TrackManagement.Api.Middleware;

/// <summary>
/// Turns exceptions thrown by the services into ProblemDetails responses (RFC 7807).
/// Unknown errors are logged and returned as a generic 500, without the stack trace.
/// </summary>
public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException ex)
        {
            var errors = ex.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

            await Results.ValidationProblem(errors).ExecuteAsync(context);
        }
        catch (BusinessRuleException ex)
        {
            await Results.Problem(ex.Message, statusCode: StatusCodes.Status400BadRequest, title: "Business rule violation")
                .ExecuteAsync(context);
        }
        catch (UnauthorizedException ex)
        {
            await Results.Problem(ex.Message, statusCode: StatusCodes.Status401Unauthorized, title: "Unauthorized")
                .ExecuteAsync(context);
        }
        catch (NotFoundException ex)
        {
            await Results.Problem(ex.Message, statusCode: StatusCodes.Status404NotFound, title: "Not found")
                .ExecuteAsync(context);
        }
        catch (ConflictException ex)
        {
            await Results.Problem(ex.Message, statusCode: StatusCodes.Status409Conflict, title: "Conflict")
                .ExecuteAsync(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);

            await Results.Problem("An unexpected error occurred.", statusCode: StatusCodes.Status500InternalServerError, title: "Server error")
                .ExecuteAsync(context);
        }
    }
}
