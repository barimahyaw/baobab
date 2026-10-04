using System.Runtime.CompilerServices;

namespace Baobab.SharedKernel.Domain.Primitives;

/// <summary>
/// Base class for entities. Two entities are equal when they are of the same type
/// and share the same non-empty <see cref="Id"/>. A transient entity (one whose
/// <see cref="Id"/> is still <see cref="Guid.Empty"/>) is only equal to itself.
/// </summary>
public abstract class Entity : IEquatable<Entity>
{
    protected Entity() { }

    protected Entity(Guid id) => Id = id;

    public Guid Id { get; protected init; }

    private bool IsTransient => Id == Guid.Empty;

    public static bool operator ==(Entity? left, Entity? right)
        => left is null ? right is null : left.Equals(right);

    public static bool operator !=(Entity? left, Entity? right) => !(left == right);

    public override bool Equals(object? obj) => Equals(obj as Entity);

    public bool Equals(Entity? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        if (GetType() != other.GetType())
            return false;

        if (IsTransient || other.IsTransient)
            return false;

        return Id == other.Id;
    }

    public override int GetHashCode()
        => IsTransient
            ? RuntimeHelpers.GetHashCode(this)
            : HashCode.Combine(GetType(), Id);
}
