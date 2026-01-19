namespace FileStoring.Infrastructure;

internal sealed class FileEntity
{
    public int FileId { get; set; }

    public string Name { get; set; }
    
    public string Location { get; set; }
    
    public FileEntity(string name, string location)
    {
        Name = name;
        Location = location;
    }
    
    public FileEntity() {}
}