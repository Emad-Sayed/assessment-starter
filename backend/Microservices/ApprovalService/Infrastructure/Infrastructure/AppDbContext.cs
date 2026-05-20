using Domain.Expenses;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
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

}
