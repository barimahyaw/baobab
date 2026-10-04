using Baobab.SharedKernel.Domain.ValueObjects;

namespace Baobab.SharedKernel.Domain.Primitives;

/// <summary>
/// An entity with audit fields. The audit fields are written by the persistence
/// layer on save (see <c>AuditableContext</c>) and cannot be assigned by callers.
/// </summary>
public class EntityExtra : Entity
{
    public EntityExtra() { }

    protected EntityExtra(Guid id) : base(id) { }

    public UserId CreatedUserId { get; private set; } = default!;
    public DateTime CreatedAtUtc { get; private set; }
    public UserId? LastModifiedUserId { get; private set; }
    public DateTime? LastModifiedAtUtc { get; private set; }
    public bool IsActive { get; private set; }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;
}