using Microsoft.Extensions.DependencyInjection;
// TODO https://github.com/serilog/serilog
// - File and console logging while development, open telemetry everytime time
// - Write into DB in production
namespace FinBean.Logging;

public static class LoggingDi
{
    extension (IServiceCollection services){}
}