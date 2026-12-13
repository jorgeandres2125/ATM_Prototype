namespace Atm.Domain.Entities;

/// <summary>
/// Base of every entity: a non-empty GUID identifier and a required UTC creation date.
/// </summary>
public abstract class Entity
{
    public Guid Id { get; private init; }

    public DateTime CreatedAt { get; private init; }

    protected Entity(Guid id, DateTime createdAt)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("The identifier cannot be empty.", nameof(id));
        }

        if (createdAt.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("The creation date must be in UTC.", nameof(createdAt));
        }

        Id = id;
        CreatedAt = createdAt;
    }

    protected Entity()
    {
    }

    protected static Guid NewId() => Guid.CreateVersion7();
}
