using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Atm.Domain.Aggregates;
using Atm.Domain.Entities;
using Atm.Domain.ValueObjects;
using Atm.Infrastructure.Persistence.Seed;

namespace Atm.Infrastructure.Persistence.Configurations;

/// <summary>
/// Accounts table. The RowVersion shadow column gives optimistic concurrency on the balance, and a CHECK
/// constraint keeps the balance non-negative even if a bug skips the domain rule.
/// </summary>
internal class AccountConfiguration : EntityConfiguration<Account>
{
    private const string RowVersionColumn = "RowVersion";

    protected override string TableName => "Accounts";

    protected override void ConfigureEntity(EntityTypeBuilder<Account> builder)
    {
        builder.Property(account => account.Number).HasMaxLength(Account.NumberMaxLength).IsRequired();
        builder.Property(account => account.Name).HasMaxLength(Account.NameMaxLength).IsRequired();
        builder.Property(account => account.Balance).IsRequired();

        builder.Property<byte[]>(RowVersionColumn).IsRowVersion();

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(account => account.UserId)
            .HasConstraintName("FK_Accounts_Users")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(account => account.Number)
            .HasDatabaseName("UX_Accounts_Number")
            .IsUnique();

        builder.HasData(AtmSeedData.Accounts.Select(account => new
        {
            account.Id,
            UserId = AtmSeedData.UserId,
            account.Number,
            account.Name,
            Balance = Money.Create(account.OpeningBalance),
            CreatedAt = AtmSeedData.CreatedAt,
        }));
    }

    protected override void ConfigureTable(TableBuilder<Account> table) =>
        table.HasCheckConstraint("CK_Accounts_Balance_NonNegative", "[Balance] >= 0");
}
