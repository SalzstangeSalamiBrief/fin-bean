namespace FinBean.Api.Options.HeaderOptions;

public static class HeaderOptionsDi
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddHeaderOptions()
        {
            services.AddOptions<Options.HeaderOptions.HeaderOptions>()
                .BindConfiguration(nameof(Options.HeaderOptions.HeaderOptions))
                .ValidateDataAnnotations()
                .ValidateOnStart();

            return services;
        }
    }
}