using Atm.Application.Abstractions.Services;
using Atm.Application.Commands;
using Atm.Application.DTOs;
using Atm.Application.UseCases;

namespace Atm.Application.ApplicationServices;

/// <summary>
/// Entry point for transfers between the current user's accounts. It delegates to the transfer use case.
/// </summary>
internal class TransferService(TransferUseCase transfer) : ITransferService
{
    public Task<TransferDto> TransferAsync(TransferCommand command, CancellationToken cancellationToken) =>
        transfer.ExecuteAsync(command, cancellationToken);
}
