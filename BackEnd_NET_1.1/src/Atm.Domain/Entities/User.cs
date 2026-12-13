using System.ComponentModel.DataAnnotations;
using Atm.Domain.Utilities;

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

    private User(Guid id, string name, string email, DateTime createdAt)
        : base(id, createdAt)
    {
        Name = name;
        Email = email;
    }

    public static User Create(string name, string email, DateTime createdAt) =>
        new(
            NewId(),
            Guard.RequiredText(name, nameof(Name), NameMaxLength),
            Guard.RequiredText(NormalizeEmail(email), nameof(Email), EmailMaxLength),
            createdAt);

    private static string NormalizeEmail(string? email) => email?.Trim().ToLowerInvariant() ?? string.Empty;
}
