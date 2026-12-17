using Atm.Application.Exceptions;
using Atm.Domain.Aggregates;
using Atm.Domain.DomainServices;
using Atm.Domain.RepositoryInterfaces;

namespace Atm.Application.UseCases;

/// <summary>
/// Loads an account for update only when it belongs to the current user; otherwise it is reported as not found.
/// </summary>
internal static class AccountRepositoryExtensions
{
    public static async Task<Account> GetOwnedForUpdateAsync(
        this IAccountRepository accounts,
        Guid accountId,
        ICurrentUser currentUser,
        CancellationToken cancellationToken)
    {
        var account = await accounts.GetForUpdateAsync(accountId, cancellationToken);

        return account is not null && account.UserId == currentUser.Id
            ? account
            : throw new NotFoundException(nameof(Account), accountId);
    }
}
