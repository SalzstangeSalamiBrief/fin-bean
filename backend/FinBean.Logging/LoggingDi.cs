using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace FinBean.Logging;

public static class LoggingDi
{
    extension(IServiceCollection services)
    {
        // TODO ADD LOG CONTEXT WITH CORELATION ID
        public IServiceCollection AddAppLogging()
        {
            services.AddSerilog((serviceProvider, config) =>
                config.ReadFrom.Configuration(serviceProvider.GetRequiredService<IConfiguration>()));
            return services;
        }
    }
}