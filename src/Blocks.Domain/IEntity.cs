namespace Blocks.Domain;

public interface IEntity
{
    public int Id { get; }
}

public abstract class EntityBase : IEntity
{
    public virtual int Id { get; init; }
}