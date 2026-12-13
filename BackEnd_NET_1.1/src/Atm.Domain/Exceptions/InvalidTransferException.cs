namespace Atm.Domain.Exceptions;

/// <summary>
/// A transfer breaks a transfer rule: same source and destination, or accounts of different users.
/// </summary>
public class InvalidTransferException(string message) : DomainException(message);
