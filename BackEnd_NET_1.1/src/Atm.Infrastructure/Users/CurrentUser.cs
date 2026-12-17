using Atm.Domain.DomainServices;

namespace Atm.Infrastructure.Users;

/// <summary>
/// Current user taken from the <c>CurrentUser:Id</c> setting, because the exercise has a single user and no authentication.
/// </summary>
/// <param name="id"></param>
internal class CurrentUser(Guid id) : ICurrentUser
{
    public Guid Id { get; } = id;
}
