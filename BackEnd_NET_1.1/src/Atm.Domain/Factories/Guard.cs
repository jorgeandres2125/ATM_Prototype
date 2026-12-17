using Atm.Domain.Exceptions;

namespace Atm.Domain.Factories;

/// <summary>
/// Invariant checks used by the factories before they build an entity.
/// </summary>
internal static class Guard
{
    public static string RequiredText(string? value, string propertyName, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainValidationException(propertyName, $"{propertyName} is required.");
        }

        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
        {
            throw new DomainValidationException(propertyName, $"{propertyName} cannot exceed {maxLength} characters.");
        }

        return trimmed;
    }

    public static Guid RequiredId(Guid value, string propertyName)
    {
        if (value == Guid.Empty)
        {
            throw new DomainValidationException(propertyName, $"{propertyName} is required.");
        }

        return value;
    }
}
