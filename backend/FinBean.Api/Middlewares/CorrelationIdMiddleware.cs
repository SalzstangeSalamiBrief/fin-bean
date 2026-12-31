using System.Diagnostics;
using FinBean.Api.Options;
using FinBean.Api.Options.HeaderOptions;
using Microsoft.Extensions.Options;
using FinBean.Logging.Extensions;

namespace FinBean.Api.Middlewares;

public class CorrelationIdMiddleware(RequestDelegate next, IOptions<HeaderOptions> options)
{
    private readonly string _headerName = options.Value.CorrelationIdHeaderName;

    public async Task InvokeAsync(HttpContext context)
    {
        var incoming = context.Request.Headers[_headerName].FirstOrDefault();
        var correlationId = IsValid(incoming)
            ? incoming!
            : Activity.Current?.TraceId.ToString() ?? Guid.NewGuid().ToString("N");

        context.TraceIdentifier = correlationId;
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[_headerName] = correlationId;
            return Task.CompletedTask;
        });

        using (AppLogContext.PushCorrelationId(correlationId))
        {
            await next(context);
        }
    }

    // Never trust client input in logs: limit length and characters to prevent log injection.
    private static bool IsValid(string? value)
    {
        return !string.IsNullOrWhiteSpace(value)
               && value.Length <= 64
               && value.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_');
    }
}