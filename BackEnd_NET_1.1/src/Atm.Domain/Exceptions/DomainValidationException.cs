namespace Atm.Domain.Exceptions;

/// <summary>
/// A value does not satisfy an entity invariant. <see cref="PropertyName"/> identifies the offending value.
/// </summary>
public class DomainValidationException(string propertyName, string message) : DomainException(message)
{
    public string PropertyName { get; } = propertyName;
}
