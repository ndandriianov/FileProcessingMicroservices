using DTOs;

namespace FileAnalysis.UseCases;

public interface IFileAnalysisService
{
    Task<ResultDto> AnalyzeFileAsync(int id);
    
    byte[] GetCloud(int id);
}