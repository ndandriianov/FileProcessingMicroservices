using FileStoring.Infrastructure.Db;
using FileStoring.UseCases;
using DTOs;
using FileStorage;

namespace FileStoring.Infrastructure;

internal sealed class FileRepository(IFileStorageService fileStorageService, AppDbContext dbContext) : IFileRepository
{
    public int Add(FileDto file)
    {
        var entity = file.ToEntity();
        
        var equal = dbContext.Files.FirstOrDefault(f => f.Location == entity.Location && f.Name == entity.Name);
        if (equal is not null) return equal.FileId;
        
        var existing = dbContext.Files.FirstOrDefault(f => f.Location == entity.Location);
        if (existing is null) fileStorageService.SaveContentAsStringAsync(entity.Location, file.Content);
        
        dbContext.Files.Add(entity);
        dbContext.SaveChanges();
        
        return entity.FileId;
    }

    public FileDto Get(int id)
    {
        var entity = dbContext.Files.FirstOrDefault(f => f.FileId == id);
        
        if (entity == null) throw new KeyNotFoundException($"Файл с ID {id} не найден");

        var content = fileStorageService.ReadContentAsStringAsync(entity.Location);
        return new FileDto(entity.Name, content.Result);
    }
}