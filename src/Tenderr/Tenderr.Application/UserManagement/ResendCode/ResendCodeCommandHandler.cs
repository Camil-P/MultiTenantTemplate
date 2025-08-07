using MediatR;
using Microsoft.AspNetCore.Identity;
using Tenderr.Application.Common.Interfaces.Mail;
using Tenderr.Application.Common.Interfaces.Util;
using Tenderr.Contracts.Auth;
using Tenderr.Domain.Entities;

namespace Tenderr.Application.UserManagement.ResendCode;


public class ResendVerificationCodeCommandHandler(
    UserManager<User> userManager,
    // IMailService mailService,
    ICodeService codeService) 
    : IRequestHandler<ResendCodeCommand, VerificationResponse>
{
    public async Task<VerificationResponse> Handle(ResendCodeCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user == null)
        {
            // Return a generic message to prevent user enumeration
            return new VerificationResponse(true, "If an account with this email exists, a new verification code has been sent.");
        }

        if (user.EmailConfirmed)
        {
            return new VerificationResponse(false, "This email address has already been verified.");
        }
        
        // Generate a new code and its details
        var verificationCode = codeService.GenerateRandomCode();
        var expiresAt = DateTime.UtcNow.AddMinutes(15);
        var fullName = $"{user.FirstName} {user.LastName}".Trim();
        Console.WriteLine(verificationCode);
        // await mailService.SendRegisterMailAsync(
        //     to: user.Email,
        //     userName: fullName,
        //     code: verificationCode,
        //     date: expiresAt.ToShortDateString() 
        // );

        // Create the new entity and add it to the user's collection
        var emailVerification = new EmailVerification
        {
            User = user,
            CodeHash = codeService.HashCode(verificationCode),
            ExpiresAt = expiresAt
        };
        user.EmailVerifications.Add(emailVerification);

        var result = await userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            return new VerificationResponse(false, "An error occurred while sending a new code. Please try again.");
        }

        return new VerificationResponse(true, "A new verification code has been sent to your email address.");
    }
}
