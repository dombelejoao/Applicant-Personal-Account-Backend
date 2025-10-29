
using Shared.Domain;

namespace Shared.Infrastructure.Ef;

public abstract class BaseEntity : Entity
{
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}

