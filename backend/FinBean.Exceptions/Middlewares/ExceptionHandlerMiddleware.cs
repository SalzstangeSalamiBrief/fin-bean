using FinBean.Exceptions.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FinBean.Exceptions.Middlewares;

/// <summary>
///     Converts unhandled exceptions into ProblemDetails responses. Exception details are only
///     included in the response body when running in the Development environment.
/// </summary>
public class ExceptionHandlerMiddleware(
    IHostEnvironment environment,
    IProblemDetailsService problemDetailsService,
    ILogger<ExceptionHandlerMiddleware> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(
            exception,
            "Unhandled exception while processing {Method} {Path}",
            httpContext.Request.Method,
            httpContext.Request.Path);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        // TODO CHECK SECURITY CONSIDERATION => DONT BLEED INTERNAL ERRORS INTO THE RESPONSE 
        var responseException = exception switch
        {
            FinBeanBaseException finBeanException => finBeanException.ToProblemDetails(),
            _ => GetDefaultException()
        };


        httpContext.Response.StatusCode = responseException.Status ?? StatusCodes.Status500InternalServerError;
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = responseException
        });
    }

    private ProblemDetails GetDefaultException()
    {
        return new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "An unexpected error occurred."
        };
    }
}