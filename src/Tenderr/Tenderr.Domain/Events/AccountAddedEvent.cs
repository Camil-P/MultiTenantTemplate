using Tenderr.Domain.Common;

namespace Tenderr.Domain.Events;

public record AccountAddedEvent(Guid AccountId, Guid OrganizationId, Guid UserId, string Email, string FullName) : IDomainEvent;
