using DTOs;

namespace FileAnalysis.UseCases.InfrastructureInterfaces;

public interface IFileService
{
    Task<FileDto?> GetFileAsync(int id);
}