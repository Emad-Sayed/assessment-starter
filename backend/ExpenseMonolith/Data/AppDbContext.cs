using ExpenseMonolith.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseMonolith.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Expense> Expenses => Set<Expense>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Expense>()
            .HasIndex(x => x.ExternalReference)
            .IsUnique(false);

        modelBuilder.Entity<Expense>()
            .Property(p => p.RowVersion)
            .IsRowVersion()
            .HasDefaultValue(new byte[0]);

    }
}
