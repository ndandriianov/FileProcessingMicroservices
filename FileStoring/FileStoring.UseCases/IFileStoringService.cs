using DTOs;

namespace FileStoring.UseCases;

public interface IFileStoringService
{
    int AddFile(FileDto file);
    FileDto GetFile(int fileId);
}