using System.ComponentModel.DataAnnotations;

namespace Atm.Domain.Entities;

/// <summary>
/// Owner of the accounts. Every operation is scoped to the current user's accounts.
/// </summary>
public class User : Entity
{
    public const int NameMaxLength = 100;
    public const int EmailMaxLength = 256;

    [MaxLength(NameMaxLength)]
    public string Name { get; private set; } = null!;

    [MaxLength(EmailMaxLength)]
    public string Email { get; private set; } = null!;

    private User()
    {
    }

    internal User(Guid id, string name, string email, DateTime createdAt)
        : base(id, createdAt)
    {
        Name = name;
        Email = email;
    }
}
