namespace FileStorage;

internal sealed class FileStorageService : IFileStorageService
{
    private readonly string _basePath = Environment.GetEnvironmentVariable("FILE_STORAGE_PATH") 
                                        ?? throw new InvalidOperationException("FILE_STORAGE_PATH is not set.");

    public async Task SaveContentAsStringAsync(string location, string content)
    {
        var path = Path.Combine(_basePath, location);
        Directory.CreateDirectory(_basePath);
        await File.WriteAllTextAsync(path, content);
    }

    public async Task SaveContentAsBytesAsync(string location, byte[] content)
    {
        var path = Path.Combine(_basePath, location);
        Directory.CreateDirectory(_basePath);
        await File.WriteAllBytesAsync(path, content);
    }

    public async Task<string> ReadContentAsStringAsync(string location)
    {
        var path = Path.Combine(_basePath, location);
        
        Console.WriteLine($"Read location: {path}");
        
        var content = await File.ReadAllTextAsync(path);
        return content;
    }

    public async Task<byte[]> ReadContentAsBytesAsync(string location)
    {
        var path = Path.Combine(_basePath, location);
        
        Console.WriteLine($"Read location: {path}");
        
        var content = await File.ReadAllBytesAsync(path);
        return content;
    }
}