namespace Atm.Domain.Exceptions;

/// <summary>
/// Violation of a domain business rule.
/// </summary>
public abstract class DomainException(string message) : Exception(message);
