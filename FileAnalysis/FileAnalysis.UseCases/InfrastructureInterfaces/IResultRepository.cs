using FileAnalysis.Entities;

namespace FileAnalysis.UseCases.InfrastructureInterfaces;

public interface IResultRepository
{
    void Add(AnalysisResult result, byte[] cloud);
    AnalysisResult? Get(int id);
    byte[] GetCloud(int id);
}