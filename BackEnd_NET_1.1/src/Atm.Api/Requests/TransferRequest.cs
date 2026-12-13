using Atm.Application.DTOs;

namespace Atm.Api.Requests;

/// <summary>
/// Body of a transfer between two accounts of the current user.
/// </summary>
public record class TransferRequest(Guid SourceAccountId, Guid DestinationAccountId, decimal Amount)
{
    public TransferRequestDto ToDto() => new(SourceAccountId, DestinationAccountId, Amount);
}
