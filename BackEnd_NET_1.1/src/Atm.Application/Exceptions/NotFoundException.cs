namespace Atm.Application.Exceptions;

/// <summary>
/// The resource does not exist or does not belong to the current user. Both cases look the same
/// so the response does not reveal whether another user's resource exists.
/// </summary>
public class NotFoundException(string resourceName, Guid id)
    : Exception($"{resourceName} '{id}' was not found.");
