using Atm.Application.Commands;
using Atm.Application.DTOs;

namespace Atm.Application.Abstractions.Services;

/// <summary>
/// Transfers between two accounts of the current user.
/// </summary>
public interface ITransferService
{
    Task<TransferDto> TransferAsync(TransferCommand command, CancellationToken cancellationToken);
}
