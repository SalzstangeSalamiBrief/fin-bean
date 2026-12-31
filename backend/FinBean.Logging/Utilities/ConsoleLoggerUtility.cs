using Serilog;
using Serilog.Core;

namespace FinBean.Logging.Utilities;

public static class ConsoleLoggerUtility
{
    public static Logger GetNewConsoleLogger()
    {
        var logger = new LoggerConfiguration().WriteTo.Console().CreateLogger();
        return logger;
    }
}