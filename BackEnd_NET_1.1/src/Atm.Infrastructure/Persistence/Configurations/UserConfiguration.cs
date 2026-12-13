using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Atm.Domain.Entities;
using Atm.Infrastructure.Persistence.Seed;

namespace Atm.Infrastructure.Persistence.Configurations;

/// <summary>
/// Users table and the seeded user.
/// </summary>
internal class UserConfiguration : EntityConfiguration<User>
{
    protected override string TableName => "Users";

    protected override void ConfigureEntity(EntityTypeBuilder<User> builder)
    {
        builder.Property(user => user.Name).HasMaxLength(User.NameMaxLength).IsRequired();
        builder.Property(user => user.Email).HasMaxLength(User.EmailMaxLength).IsRequired();

        builder.HasData(new
        {
            Id = AtmSeedData.UserId,
            Name = "Demo User",
            Email = "demo.user@atm.local",
            CreatedAt = AtmSeedData.CreatedAt,
        });
    }
}
