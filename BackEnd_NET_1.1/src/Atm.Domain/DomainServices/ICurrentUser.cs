namespace Atm.Domain.DomainServices;

/// <summary>
/// User on whose behalf the request runs. Today it is the seeded user from configuration;
/// with authentication it would come from the token without changing the use cases.
/// </summary>
public interface ICurrentUser
{
    Guid Id { get; }
}
