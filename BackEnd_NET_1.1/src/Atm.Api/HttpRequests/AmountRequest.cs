using Atm.Application.Commands;

namespace Atm.Api.HttpRequests;

/// <summary>
/// Body of a deposit or a withdrawal: a positive amount with at most two decimal places.
/// </summary>
public record class AmountRequest(decimal Amount)
{
    public DepositCommand ToDepositCommand(Guid accountId) => new(accountId, Amount);

    public WithdrawCommand ToWithdrawCommand(Guid accountId) => new(accountId, Amount);
}
