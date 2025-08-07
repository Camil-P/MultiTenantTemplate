using System.Security.Cryptography;
using System.Text;
using MediatR;
using Tenderr.Application.Common.Interfaces.Persistence;
using Tenderr.Application.Common.Interfaces.Util;
using Tenderr.Domain.Entities;
using Tenderr.Domain.Events;

namespace Tenderr.Application.UserManagement.DomainEventHandlers;

public class SendVerificationEmailOnUserRegistered(
    // IMailService mailService,
    ICodeService codeService,
    IEmailVerificationRepository emailVerificationRepository) : INotificationHandler<UserRegisteredEvent>
{
    public async Task Handle(UserRegisteredEvent notification, CancellationToken cancellationToken)
    {
        var verificationCode = codeService.GenerateRandomCode();

        var codeHash = codeService.HashCode(verificationCode);

        var expiresAt = DateTime.UtcNow.AddMinutes(15); // Or your preferred duration

        var emailVerification = new EmailVerification
        {
            UserId = notification.UserId,
            CodeHash = codeHash,
            ExpiresAt = expiresAt
        };

        await emailVerificationRepository.AddAsync(emailVerification);
        
        var fullName = $"{notification.FirstName} {notification.LastName}".Trim();
        Console.WriteLine(verificationCode);
        // await mailService.SendRegisterMailAsync(
        //     to: notification.Email,
        //     userName: fullName,
        //     code: verificationCode,
        //     date: expiresAt.ToShortDateString() 
        // );
    }

}
