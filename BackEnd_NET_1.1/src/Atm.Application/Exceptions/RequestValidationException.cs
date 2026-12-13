namespace Atm.Application.Exceptions;

/// <summary>
/// The request fails input validation. Errors are grouped by property.
/// </summary>
public class RequestValidationException(IReadOnlyDictionary<string, string[]> errors)
    : Exception("One or more request values are not valid.")
{
    public IReadOnlyDictionary<string, string[]> Errors { get; } = errors;
}
