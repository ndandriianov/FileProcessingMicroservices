using FileAnalysis.Infrastructure.Db;
using FileAnalysis.Infrastructure.Wordcloud;
using FileAnalysis.UseCases.InfrastructureInterfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FileAnalysis.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IWordCloudService, WordCloudService>();
        services.AddSingleton<IFileService, FileService.FileService>();
        
        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
        {
            var configuration = serviceProvider.GetRequiredService<IConfiguration>();
            var connectionString = configuration.GetConnectionString("Default");
            options.UseNpgsql(connectionString);
        });
        services.AddHostedService<DatabaseMigrator>();

        services.AddScoped<IResultRepository, ResultRepository>();

        return services;
    }
}