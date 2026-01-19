using Microsoft.Extensions.DependencyInjection;

namespace FileStorage;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCommon(this IServiceCollection services)
    {
        services.AddSingleton<IFileStorageService, FileStorageService>();
        
        return services;
    }
}