using DTOs;
using FileAnalysis.Entities;
using Microsoft.EntityFrameworkCore;

namespace FileAnalysis.Infrastructure.Db;

internal sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AnalysisResult> Results { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AnalysisResult>(e =>
        {
            e.HasKey(r => r.Id);
            e.Property(r => r.SymbolCount).IsRequired();
            e.Property(r => r.WordCount).IsRequired();
            e.Property(r => r.CloudLocation).IsRequired();
        });
    }
}