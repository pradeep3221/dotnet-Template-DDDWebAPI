namespace BuildingBlocks.Domain.Base;

public abstract class Entity : IEquatable<Entity>
{
    public Guid Id { get; protected set; }

    public override bool Equals(object? obj) =>
        obj is Entity other && Id.Equals(other.Id);

    public bool Equals(Entity? other) =>
        other is not null && Id.Equals(other.Id);

    public override int GetHashCode() => Id.GetHashCode();

    public static bool operator ==(Entity? left, Entity? right) =>
        left is null ? right is null : left.Equals(right);

    public static bool operator !=(Entity? left, Entity? right) =>
        !(left == right);
}
