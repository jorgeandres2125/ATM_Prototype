using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Atm.Domain.Entities;

namespace Atm.Infrastructure.Persistence.Configurations;

/// <summary>
/// Shared configuration of every entity. The GUID primary key is NONCLUSTERED and the CLUSTERED index is on
/// CreatedAt: SQL Server sorts uniqueidentifier by its last bytes, so a GUID clustered key would fragment the table,
/// while CreatedAt grows monotonically.
/// </summary>
internal abstract class EntityConfiguration<TEntity> : IEntityTypeConfiguration<TEntity>
    where TEntity : Entity
{
    protected abstract string TableName { get; }

    public void Configure(EntityTypeBuilder<TEntity> builder)
    {
        builder.ToTable(TableName, ConfigureTable);

        builder.HasKey(entity => entity.Id)
            .HasName($"PK_{TableName}")
            .IsClustered(false);

        builder.Property(entity => entity.Id).ValueGeneratedNever();

        builder.Property(entity => entity.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(entity => entity.CreatedAt)
            .HasDatabaseName($"CIX_{TableName}_CreatedAt")
            .IsClustered();

        ConfigureEntity(builder);
    }

    protected abstract void ConfigureEntity(EntityTypeBuilder<TEntity> builder);

    protected virtual void ConfigureTable(TableBuilder<TEntity> table)
    {
    }
}
