namespace THEONEEAD.Domain.Common;

public abstract class Entity<TId> where TId : struct, IEquatable<TId>
{
    public TId Id { get; protected set; }

    public override bool Equals(object? obj)
    {
        if (obj is not Entity<TId> other) return false;
        if (ReferenceEquals(this, other)) return true;
        return Id.Equals(other.Id) && GetType() == other.GetType();
    }

    public override int GetHashCode() => HashCode.Combine(GetType(), Id);
}
