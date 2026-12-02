using AuthService.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.API.ExceptionHandling
{
    internal sealed class GlobalExceptionHandler(
        IProblemDetailsService problemDetailsService,
        ILogger<GlobalExceptionHandler> logger
    ) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var (status, title, expected) = exception switch
            {
                DomainException => (StatusCodes.Status400BadRequest, "Business rule violation", true),
                UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Unauthorized", true),
                _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred", false)
            };

            if (expected)
                logger.LogWarning(exception, "Handled exception: {Message}", exception.Message);
            else
                logger.LogError(exception, "Unhandled exception occurred");

            httpContext.Response.StatusCode = status;

            return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = new ProblemDetails
                {
                    Status = status,
                    Title = title,
                    // Never leak internal exception messages for unexpected (500) errors.
                    Detail = expected ? exception.Message : null
                }
            });
        }
    }
}
