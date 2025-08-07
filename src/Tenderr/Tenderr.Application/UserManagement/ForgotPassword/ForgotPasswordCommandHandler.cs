using MediatR;
using Microsoft.AspNetCore.Identity;
using Tenderr.Application.Common.Interfaces.Mail;
using Tenderr.Application.Common.Interfaces.Persistence;
using Tenderr.Application.Common.Interfaces.Persistence.Design;
using Tenderr.Application.Common.Interfaces.Util;
using Tenderr.Contracts.Auth;
using Tenderr.Domain.Entities;

namespace Tenderr.Application.UserManagement.ForgotPassword;

public class ForgotPasswordCommandHandler(
    UserManager<User> userManager,
    IPasswordResetTokenRepository tokenRepository,
    // IMailService mailService,
    IUnitOfWork unitOfWork,
    ICodeService codeService)
    : IRequestHandler<ForgotPasswordCommand, PasswordResetResponse>
{
    public async Task<PasswordResetResponse> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user == null)
        {
            // Return a generic message to prevent leaking info on which emails are registered
            return new PasswordResetResponse(true, "If an account with this email exists, a password reset code has been sent.");
        }

        var code = codeService.GenerateRandomCode();
        var resetToken = new PasswordResetToken
        {
            UserId = user.Id,
            CodeHash = codeService.HashCode(code),
            ExpiresAt = DateTime.UtcNow.AddMinutes(15) // Short expiry for security
        };

        await tokenRepository.AddAsync(resetToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // You will need a new method in your mail service for this
        // await mailService.SendResetPasswordMailAsync(user.Email, $"{user.FirstName} {user.LastName}".Trim(), code);

        return new PasswordResetResponse(true, "If an account with this email exists, a password reset code has been sent.");
    }
}
