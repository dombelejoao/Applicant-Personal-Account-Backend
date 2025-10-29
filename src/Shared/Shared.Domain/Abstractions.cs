
namespace Shared.Domain;

public abstract class Entity
{
    public Guid Id { get; set; }
}

public interface IAggregateRoot {}

