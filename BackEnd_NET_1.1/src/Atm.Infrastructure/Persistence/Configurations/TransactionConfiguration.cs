using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Atm.Domain.Aggregates;
using Atm.Domain.Entities;
using Atm.Domain.Enums;
using Atm.Domain.ValueObjects;
using Atm.Infrastructure.Persistence.Seed;

namespace Atm.Infrastructure.Persistence.Configurations;

/// <summary>
/// Transactions table. The (AccountId, CreatedAt DESC) index serves the paged history and also covers the foreign key.
/// </summary>
internal class TransactionConfiguration : EntityConfiguration<Transaction>
{
    private const int TypeMaxLength = 20;

    protected override string TableName => "Transactions";

    protected override void ConfigureEntity(EntityTypeBuilder<Transaction> builder)
    {
        builder.Property(transaction => transaction.Type)
            .HasConversion<string>()
            .HasMaxLength(TypeMaxLength)
            .IsRequired();

        builder.Property(transaction => transaction.Amount).IsRequired();
        builder.Property(transaction => transaction.BalanceAfter).IsRequired();

        builder.HasOne<Account>()
            .WithMany()
            .HasForeignKey(transaction => transaction.AccountId)
            .HasConstraintName("FK_Transactions_Accounts")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(transaction => new { transaction.AccountId, transaction.CreatedAt })
            .HasDatabaseName("IX_Transactions_AccountId_CreatedAt")
            .IsDescending(false, true);

        builder.HasData(AtmSeedData.Accounts.Select(account => new
        {
            Id = account.OpeningDepositId,
            AccountId = account.Id,
            Type = TransactionTypeEnum.Deposit,
            Amount = Money.Create(account.OpeningBalance),
            BalanceAfter = Money.Create(account.OpeningBalance),
            CreatedAt = AtmSeedData.OpeningDepositAt,
        }));
    }

    protected override void ConfigureTable(TableBuilder<Transaction> table) =>
        table.HasCheckConstraint("CK_Transactions_Amount_Positive", "[Amount] > 0");
}
