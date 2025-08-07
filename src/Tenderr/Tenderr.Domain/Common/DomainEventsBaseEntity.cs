using System.ComponentModel.DataAnnotations.Schema;

namespace Tenderr.Domain.Common;

public class DomainEventsBaseEntity : BaseEntity, IHasDomainEvents
{
    [NotMapped]
    private readonly List<IDomainEvent> _domainEvents = [];
    
    [NotMapped]
    public IReadOnlyCollection<IDomainEvent> DomainEvents 
        => _domainEvents.AsReadOnly();

    public void AddDomainEvent(IDomainEvent domainEvent) 
        => _domainEvents.Add(domainEvent);

    public void ClearDomainEvents() 
        => _domainEvents.Clear();
}
