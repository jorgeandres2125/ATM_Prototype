using Atm.Domain.Aggregates;

namespace Atm.Domain.Factories;

/// <summary>
/// Opens a new account: validates the owner, number and name, generates a version 7 GUID and starts the balance at zero.
/// </summary>
public static class AccountFactory
{
    public static Account Open(Guid userId, string number, string name, DateTime createdAt) =>
        new(
            Guid.CreateVersion7(),
            Guard.RequiredId(userId, nameof(Account.UserId)),
            Guard.RequiredText(number, nameof(Account.Number), Account.NumberMaxLength),
            Guard.RequiredText(name, nameof(Account.Name), Account.NameMaxLength),
            createdAt);
}
