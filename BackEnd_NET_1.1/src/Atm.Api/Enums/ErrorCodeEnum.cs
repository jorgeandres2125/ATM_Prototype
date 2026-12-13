namespace Atm.Api.Enums;

/// <summary>
/// Stable error code returned in every error response, so clients can react to an error without parsing its message.
/// </summary>
public enum ErrorCodeEnum
{
    ValidationFailed,
    NotFound,
    InsufficientFunds,
    InvalidTransfer,
    Conflict,
    RequestFailed,
    RequestCancelled,
    InternalError,
}
