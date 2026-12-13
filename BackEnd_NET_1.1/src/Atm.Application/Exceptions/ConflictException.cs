namespace Atm.Application.Exceptions;

/// <summary>
/// The request conflicts with the current state of the data, for example a concurrent change to the same account.
/// It keeps the original database exception so the log shows what was rejected.
/// </summary>
public class ConflictException(string message, Exception? innerException = null) : Exception(message, innerException);
