namespace FileStorage;

public interface IFileStorageService
{
    Task SaveContentAsStringAsync(string location, string content);
    Task SaveContentAsBytesAsync(string location, byte[] content);
    
    Task<string> ReadContentAsStringAsync(string location);
    Task<byte[]> ReadContentAsBytesAsync(string location);
}