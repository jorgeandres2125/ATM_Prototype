using Mapster;
using Atm.Application.DTOs;
using Atm.Domain.Entities;

namespace Atm.Application.Mappings;

/// <summary>
/// Mapster configuration for ledger entries.
/// </summary>
internal class TransactionMappingRegister : IRegister
{
    public void Register(TypeAdapterConfig config) => config.NewConfig<Transaction, TransactionDto>();
}
