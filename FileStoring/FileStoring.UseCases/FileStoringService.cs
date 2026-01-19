using Microsoft.Extensions.DependencyInjection;
using DTOs;

namespace FileStoring.UseCases;

internal sealed class FileStoringService(IServiceScopeFactory serviceScopeFactory) : IFileStoringService
{
    public int AddFile(FileDto file)
    {
        using var scope = serviceScopeFactory.CreateScope();
        var fileRepository = scope.ServiceProvider.GetService<IFileRepository>();
        return fileRepository.Add(file);
    }

    public FileDto GetFile(int fileId)
    {
        using var scope = serviceScopeFactory.CreateScope();
        var fileRepository = scope.ServiceProvider.GetService<IFileRepository>();
        return fileRepository.Get(fileId);
    }
}