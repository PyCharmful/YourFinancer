using Microsoft.EntityFrameworkCore;

namespace Database;

public class FinancerContext : DbContext
{
    // Оставляем для design-time (миграции через dotnet ef) и OnConfiguring-fallback
    public FinancerContext()
    {
    }

    // Это использует AddDbContext из Startup.cs
    public FinancerContext(DbContextOptions<FinancerContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlite("Data Source=financer.db");
    }
}