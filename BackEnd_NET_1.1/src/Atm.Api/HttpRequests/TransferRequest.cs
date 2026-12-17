using Atm.Application.Commands;

namespace Atm.Api.HttpRequests;

/// <summary>
/// Body of a transfer between two accounts of the current user.
/// </summary>
public record class TransferRequest(Guid SourceAccountId, Guid DestinationAccountId, decimal Amount)
{
    public TransferCommand ToCommand() => new(SourceAccountId, DestinationAccountId, Amount);
}
