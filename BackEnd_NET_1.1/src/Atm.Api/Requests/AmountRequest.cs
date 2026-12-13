using Atm.Application.DTOs;

namespace Atm.Api.Requests;

/// <summary>
/// Body of a deposit or a withdrawal: a positive amount with at most two decimal places.
/// </summary>
public record class AmountRequest(decimal Amount)
{
    public DepositRequestDto ToDepositDto(Guid accountId) => new(accountId, Amount);

    public WithdrawRequestDto ToWithdrawDto(Guid accountId) => new(accountId, Amount);
}
