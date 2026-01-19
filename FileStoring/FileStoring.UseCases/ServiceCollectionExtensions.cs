using Microsoft.Extensions.DependencyInjection;

namespace FileStoring.UseCases;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddSingleton<IFileStoringService, FileStoringService>();
        
        return services;
    }
}