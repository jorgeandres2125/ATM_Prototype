namespace Atm.Application.DTOs;

/// <summary>
/// Moves an amount between two accounts of the current user if the source balance covers it.
/// </summary>
public record class TransferRequestDto(Guid SourceAccountId, Guid DestinationAccountId, decimal Amount);
