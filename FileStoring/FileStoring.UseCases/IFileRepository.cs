using DTOs;

namespace FileStoring.UseCases;

public interface IFileRepository
{
    int Add(FileDto file);
    FileDto Get(int id);
}