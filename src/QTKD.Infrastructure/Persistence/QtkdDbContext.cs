using Microsoft.EntityFrameworkCore;
using QTKD.Domain.Entities;

namespace QTKD.Infrastructure.Persistence;

public class QtkdDbContext(DbContextOptions<QtkdDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Contract> Contracts => Set<Contract>();
    public DbSet<PriceList> PriceLists => Set<PriceList>();
    public DbSet<PriceItem> PriceItems => Set<PriceItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(QtkdDbContext).Assembly);
        SeedData.Apply(modelBuilder);
    }
}
