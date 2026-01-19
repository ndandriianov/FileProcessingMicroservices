using Microsoft.Extensions.DependencyInjection;

namespace FileAnalysis.UseCases;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddSingleton<IFileAnalysisService, FileAnalysisService>();
        
        return services;
    }
}