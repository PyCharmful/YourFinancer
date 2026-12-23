using Microsoft.EntityFrameworkCore;

namespace Database;

public class FinancerContext : DbContext
{
    public FinancerContext() { }

    public FinancerContext(DbContextOptions<FinancerContext> options) : base(options) { }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Expense> Expenses { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlite("Data Source=financer.db");
    }
}