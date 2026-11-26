namespace ExpiraDa.Shared.Kernel.Domain;

/// <summary>Provides an identity for a domain object.</summary>
/// <typeparam name="TId">The type of the entity identifier.</typeparam>
public abstract class Entity<TId> where TId : notnull
{
    /// <summary>Initializes a domain entity with its identifier.</summary>
    /// <param name="id">The entity identifier.</param>
    protected Entity(TId id) => Id = id;

    /// <summary>Gets the entity identifier.</summary>
    public TId Id { get; protected init; }
}

/// <summary>Marks a domain entity that is the consistency boundary for an aggregate.</summary>
/// <typeparam name="TId">The type of the aggregate identifier.</typeparam>
public abstract class AggregateRoot<TId> : Entity<TId> where TId : notnull
{
    /// <summary>Initializes an aggregate root with its identifier.</summary>
    /// <param name="id">The aggregate identifier.</param>
    protected AggregateRoot(TId id) : base(id) { }
}
