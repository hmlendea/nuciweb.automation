using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using NuciWeb.Automation.Configuration;

namespace NuciWeb.Automation
{
    /// <summary>
    /// Provides dependency injection registration helpers for the NuciWeb.Automation settings.
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Registers the debug settings, binding them from the supplied configuration.
        /// </summary>
        /// <param name="services">The service collection to register the settings with.</param>
        /// <param name="configuration">The configuration that holds the settings section.</param>
        /// <returns>The same service collection, to allow fluent chaining.</returns>
        public static IServiceCollection AddNuciWebAutomationDebugSettings(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.Configure<NuciWebAutomationDebugSettings>(
                configuration.GetSection(NuciWebAutomationDebugSettings.SectionName));

            services.AddSingleton(serviceProvider =>
                serviceProvider.GetRequiredService<IOptions<NuciWebAutomationDebugSettings>>().Value);

            return services;
        }
    }
}
