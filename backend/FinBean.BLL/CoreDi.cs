using FinBean.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FinBean.Core;

public static class CoreDi
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddCoreServices()
        {
            services.AddScoped<AnxietySituationSnapshotService>();
            services.AddScoped<AnxietySituationService>();
            return services;
        }
    }
}