using Microsoft.EntityFrameworkCore;
using Atm.Domain.Aggregates;
using Atm.Domain.Entities;
using Atm.Domain.ValueObjects;
using Atm.Infrastructure.Persistence.Converters;

namespace Atm.Infrastructure.Persistence;

/// <summary>
/// EF Core context over SQL Server. Dates are read back as UTC and <see cref="Money"/> is stored as decimal(18,2).
/// </summary>
public class AtmDbContext(DbContextOptions<AtmDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    public DbSet<Account> Accounts => Set<Account>();

    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AtmDbContext).Assembly);

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<Money>().HaveConversion<MoneyConverter>().HavePrecision(18, 2);
    }
}
