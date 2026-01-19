namespace FileAnalysis.UseCases.InfrastructureInterfaces;

public interface IWordCloudService
{
    Task<byte[]> GenerateWordCloudAsync(string fileContent);
}