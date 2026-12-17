using Atm.Domain.Entities;

namespace Atm.Domain.Factories;

/// <summary>
/// Creates a user: validates the name, normalizes the email to trimmed lower case and generates a version 7 GUID.
/// </summary>
public static class UserFactory
{
    public static User Create(string name, string email, DateTime createdAt) =>
        new(
            Guid.CreateVersion7(),
            Guard.RequiredText(name, nameof(User.Name), User.NameMaxLength),
            Guard.RequiredText(NormalizeEmail(email), nameof(User.Email), User.EmailMaxLength),
            createdAt);

    private static string NormalizeEmail(string? email) => email?.Trim().ToLowerInvariant() ?? string.Empty;
}
