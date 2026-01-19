using Microsoft.EntityFrameworkCore;

namespace FileStoring.Infrastructure.Db;

internal sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<FileEntity> Files { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FileEntity>(e =>
        {
            e.HasKey(f => f.FileId);
            e.Property(f => f.FileId).ValueGeneratedOnAdd();
            
            e.Property(f => f.Name).IsRequired();
            e.Property(f => f.Location).IsRequired();
        });
    }
}