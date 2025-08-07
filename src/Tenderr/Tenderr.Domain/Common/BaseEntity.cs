namespace Tenderr.Domain.Common;

/// <summary>
/// Represents a base class in the Domain layer.
/// </summary>
public abstract class BaseEntity : IBaseEntity
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
