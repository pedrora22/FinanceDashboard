using FinanceApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanceApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.Property(t => t.Description).HasMaxLength(500);
            entity.Property(t => t.Source).HasMaxLength(50);
            entity.Property(t => t.Category).HasMaxLength(100);
            entity.Property(t => t.ExternalId).HasMaxLength(100);
            entity.Property(t => t.Amount).HasPrecision(18, 2);

            entity.HasIndex(t => new { t.Source, t.ExternalId });
            entity.HasIndex(t => t.Date);
        });
    }
}
