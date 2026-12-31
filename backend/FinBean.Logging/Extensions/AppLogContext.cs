using Serilog.Context;

namespace FinBean.Logging.Extensions;

public static class AppLogContext
{
    public const string CorrelationIdProperty = "CorrelationId";
    
    public static IDisposable PushCorrelationId(string correlationId) =>
        LogContext.PushProperty(CorrelationIdProperty, correlationId);
}