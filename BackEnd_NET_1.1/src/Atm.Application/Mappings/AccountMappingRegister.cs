using Mapster;
using Atm.Application.DTOs;
using Atm.Domain.Aggregates;
using Atm.Domain.ValueObjects;

namespace Atm.Application.Mappings;

/// <summary>
/// Mapster configuration for accounts and for <see cref="Money"/>, which travels as a plain decimal.
/// </summary>
internal class AccountMappingRegister : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Money, decimal>().MapWith(money => money.Amount);
        config.NewConfig<Account, AccountDto>();
    }
}
