using Tenderr.Domain.Common;
using Tenderr.Domain.Entities;

namespace Tenderr.Domain.Events;

public record OrganizationCreatedEvent(Organization Organization, Guid UserId, string FullName, string Email) : IDomainEvent;
