using MediatR;
using Tenderr.Application.Common.Interfaces.Persistence;
using Tenderr.Application.Common.Interfaces.Persistence.Design;
using Tenderr.Domain.Entities;
using Tenderr.Domain.Enums;
using Tenderr.Domain.Events;

namespace Tenderr.Application.OrganizationManagement.DomainEventHandlers;

public class CreateOrganizationOnUserRegistered(IOrganizationRepository organizationRepository)
    : INotificationHandler<UserRegisteredEvent>
{
    public async Task Handle(UserRegisteredEvent notification, CancellationToken cancellationToken)
    {
        var fullName = $"{notification.FirstName} {notification.LastName}".Trim();
        // Create a default organization using the info from the user
        var organization = new Organization
        {
            Name = fullName,
            Type = OrganizationType.Individual,
            IsVerified = false
        };

        // Create the new event and add it to the Account entity's domain events
        var organizationCreatedEvent = new OrganizationCreatedEvent(organization, notification.UserId, fullName, notification.Email);
        organization.AddDomainEvent(organizationCreatedEvent);

        await organizationRepository.AddAsync(organization);
    }
}

