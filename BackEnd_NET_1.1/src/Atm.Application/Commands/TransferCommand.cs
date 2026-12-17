namespace Atm.Application.Commands;

/// <summary>
/// Moves an amount between two accounts of the current user if the source balance covers it.
/// </summary>
public record class TransferCommand(Guid SourceAccountId, Guid DestinationAccountId, decimal Amount);
