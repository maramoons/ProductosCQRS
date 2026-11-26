namespace Productos.Cqrs.Domain.Common;

public abstract class Entity
{
    public Guid Id { get; protected init; }
}

public class DomainException(string message) : Exception(message);
