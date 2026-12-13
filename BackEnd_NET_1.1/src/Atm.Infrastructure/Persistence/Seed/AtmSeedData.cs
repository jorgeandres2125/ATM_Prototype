namespace Atm.Infrastructure.Persistence.Seed;

/// <summary>
/// Seeded user and their accounts with fixed identifiers. <c>CurrentUser:Id</c> must match <see cref="UserId"/>.
/// Every opening balance comes from a seeded deposit, so each balance matches its ledger.
/// </summary>
internal static class AtmSeedData
{
    public static readonly Guid UserId = Guid.Parse("019b1a2c-0000-7000-8000-000000000001");
    public static readonly DateTime CreatedAt = new(2026, 12, 12, 0, 0, 0, DateTimeKind.Utc);
    public static readonly DateTime OpeningDepositAt = CreatedAt.AddMinutes(5);

    public static readonly IReadOnlyList<SeedAccount> Accounts =
    [
        new(Guid.Parse("019b1a2c-0000-7000-8000-000000001001"), Guid.Parse("019b1a2c-0000-7000-8000-000000002001"), "1001", "Savings", 5_000.00m),
        new(Guid.Parse("019b1a2c-0000-7000-8000-000000001002"), Guid.Parse("019b1a2c-0000-7000-8000-000000002002"), "1002", "Checking", 1_500.00m),
        new(Guid.Parse("019b1a2c-0000-7000-8000-000000001003"), Guid.Parse("019b1a2c-0000-7000-8000-000000002003"), "1003", "Investment", 10_000.00m),
        new(Guid.Parse("019b1a2c-0000-7000-8000-000000001004"), Guid.Parse("019b1a2c-0000-7000-8000-000000002004"), "1004", "Travel", 750.00m),
    ];

    /// <summary>
    /// A seeded account and the deposit that gives it its opening balance.
    /// </summary>
    internal record class SeedAccount(Guid Id, Guid OpeningDepositId, string Number, string Name, decimal OpeningBalance);
}
