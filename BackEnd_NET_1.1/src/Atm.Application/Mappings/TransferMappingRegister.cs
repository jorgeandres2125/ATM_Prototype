using Mapster;
using Atm.Application.DTOs;
using Atm.Domain.ValueObjects;

namespace Atm.Application.Mappings;

/// <summary>
/// Mapster configuration for the transfer receipt.
/// </summary>
internal class TransferMappingRegister : IRegister
{
    public void Register(TypeAdapterConfig config) => config.NewConfig<TransferReceipt, TransferDto>();
}
