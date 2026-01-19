using DTOs;
using FileAnalysis.Entities;
using FileAnalysis.UseCases.InfrastructureInterfaces;
using Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace FileAnalysis.UseCases;

internal sealed class FileAnalysisService(
    IWordCloudService wordCloudService,
    IServiceScopeFactory serviceScopeFactory,
    IFileService fileService) : IFileAnalysisService
{
    public async Task<ResultDto> AnalyzeFileAsync(int id)
    {
        using var scope = serviceScopeFactory.CreateScope();
        var repository = scope.ServiceProvider.GetService<IResultRepository>();
        
        var existing = repository.Get(id);

        if (existing is not null && existing.CloudLocation.Length > 0)
        {
            Console.WriteLine("---------------------------------------");
            Console.WriteLine("Результат анализа найден");
            Console.WriteLine("---------------------------------------");
            return existing.ToDto();
        }
        
        Console.WriteLine("---------------------------------------");
        Console.WriteLine("Анализ...");
        Console.WriteLine("---------------------------------------");

        var file = await fileService.GetFileAsync(id);
        if (file is null) throw new FileNotFoundException();
        
        if (string.IsNullOrEmpty(file.Content)) throw new ArgumentNullException(nameof(file.Content));
        
        var cloud = await wordCloudService.GenerateWordCloudAsync(file.Content);
        
        var words = file.Content.Split(" ", StringSplitOptions.RemoveEmptyEntries);
        
        var newResult = new AnalysisResult(
            Id: id,
            CloudLocation: cloud.Length > 0 ? HashHelper.ComputeSha256Hash(cloud) : "",
            WordCount: words.Length,
            SymbolCount: file.Content.Length
        );
        repository.Add(newResult, cloud);
        
        return newResult.ToDto();
    }

    public byte[] GetCloud(int id)
    {
        using var scope = serviceScopeFactory.CreateScope();
        var repository = scope.ServiceProvider.GetService<IResultRepository>();
        
        return repository.GetCloud(id);
    }
}