using MediatR;
using Tenderr.Application.Common.Interfaces.Persistence;
using Tenderr.Application.Common.Interfaces.Persistence.Design;
using Tenderr.Domain.Entities;
using Tenderr.Domain.Events;
using Tenderr.Domain.ValueObjects;

namespace Tenderr.Application.UserManagement.DomainEventHandlers;

public class CreateAccountOnUserRegistered(IAccountRepository repository) 
    : INotificationHandler<OrganizationCreatedEvent>
{
    public async Task Handle(OrganizationCreatedEvent notification, CancellationToken cancellationToken)
    {
        var account = new Account
        {
            UserId = notification.UserId,
            OrganizationId = notification.Organization.Id,
            Email = Email.Create(notification.Email),
            FullName = notification.FullName,
            IsActive = true,
            AccountType = AccountType.Personal
        };

        var accountAddedEvent = new AccountAddedEvent(account.Id, account.OrganizationId, account.UserId, account.FullName, account.FullName);
        account.AddDomainEvent(accountAddedEvent);

        await repository.AddAsync(account);
    }
}

