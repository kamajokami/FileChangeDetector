using FileChangeDetector.Storage.Interfaces;
using FileChangeDetector.Storage.Repositories;
using Microsoft.Extensions.DependencyInjection;


namespace FileChangeDetector.Storage.Extensions
{
    /// <summary>
    /// Extension methods for registering Storage layer services
    /// </summary>
    public static class StorageExtensions
    {
        public static IServiceCollection AddStorageServices(this IServiceCollection services)
        {
            // Register snapshot repository
            services.AddSingleton<ISnapshotRepository, JsonSnapshotRepository>();

            return services;
        }
    }
}
