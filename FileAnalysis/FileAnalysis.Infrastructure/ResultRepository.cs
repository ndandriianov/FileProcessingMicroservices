using FileAnalysis.Entities;
using FileAnalysis.Infrastructure.Db;
using FileAnalysis.UseCases;
using FileAnalysis.UseCases.InfrastructureInterfaces;
using FileStorage;

namespace FileAnalysis.Infrastructure;

internal class ResultRepository(IFileStorageService fileStorage, AppDbContext dbContext) : IResultRepository
{
    public void Add(AnalysisResult result, byte[] cloud)
    {
        var existing = dbContext.Results.FirstOrDefault(r => r.Id == result.Id);

        if (existing is not null)
        {
            if (existing.CloudLocation.Length > 0) return;
            dbContext.Results.Remove(existing);
        }
        dbContext.Results.Add(result); 
        dbContext.SaveChanges();
        
        if (result.CloudLocation.Length > 0) fileStorage.SaveContentAsBytesAsync(result.CloudLocation, cloud);
    }

    public AnalysisResult? Get(int id) => dbContext.Results.FirstOrDefault(r => r.Id == id);

    public byte[] GetCloud(int id)
    {
        var location = dbContext.Results.FirstOrDefault(r => r.Id == id)?.CloudLocation;
        return location is null ? [] : fileStorage.ReadContentAsBytesAsync(location).Result;
    }
}