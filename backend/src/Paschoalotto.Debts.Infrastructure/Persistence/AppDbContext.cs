using Microsoft.EntityFrameworkCore;
using Paschoalotto.Debts.Infrastructure.Persistence.Configurations;
using Paschoalotto.Debts.Infrastructure.Persistence.Entities;

namespace Paschoalotto.Debts.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<CustomerEntity> Customers => Set<CustomerEntity>();
    public DbSet<DebtEntity> Debts => Set<DebtEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new CustomerConfiguration());
        modelBuilder.ApplyConfiguration(new DebtConfiguration());
    }
}
