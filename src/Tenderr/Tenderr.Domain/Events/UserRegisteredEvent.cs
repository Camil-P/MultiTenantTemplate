using Tenderr.Domain.Common;

namespace Tenderr.Domain.Events;

public record UserRegisteredEvent(
    Guid UserId,
    string Email,
    string FirstName,
    string LastName,
    DateTime RegisteredAt
) : IDomainEvent;
