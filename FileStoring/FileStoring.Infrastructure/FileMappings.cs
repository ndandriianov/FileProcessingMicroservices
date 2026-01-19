using DTOs;
using Helpers;

namespace FileStoring.Infrastructure;

internal static class FileMappings
{
    public static FileEntity ToEntity(this FileDto file) => new FileEntity(
        name: file.Name,
        location: HashHelper.ComputeSha256Hash(file.Content)
    );
}