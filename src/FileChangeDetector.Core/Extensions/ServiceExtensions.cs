using FileChangeDetector.Core.IServices;
using FileChangeDetector.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FileChangeDetector.Core.Extensions
{
    /// <summary>
    /// Extension methods for registering Core layer services
    /// </summary>
    public static class ServiceExtensions
    {
        public static IServiceCollection AddCoreServices(this IServiceCollection services)
        {
            // Register file analyzer service
            services.AddScoped<IFileAnalyzerService, FileAnalyzerService>();

            return services;
        }
    }
}
