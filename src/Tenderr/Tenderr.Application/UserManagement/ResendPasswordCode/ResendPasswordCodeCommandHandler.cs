using MediatR;
using Microsoft.AspNetCore.Identity;
using Tenderr.Application.Common.Interfaces.Mail;
using Tenderr.Application.Common.Interfaces.Persistence;
using Tenderr.Application.Common.Interfaces.Persistence.Design;
using Tenderr.Application.Common.Interfaces.Util;
using Tenderr.Contracts.Auth;
using Tenderr.Domain.Entities;

namespace Tenderr.Application.UserManagement.ResendPasswordCode;

public class ResendPasswordCodeCommandHandler(
    UserManager<User> userManager,
    IPasswordResetTokenRepository tokenRepository,
    // IMailService mailService,
    IUnitOfWork unitOfWork,
    ICodeService codeService)
    : IRequestHandler<ResendPasswordCodeCommand, PasswordResetResponse>
{
    public async Task<PasswordResetResponse> Handle(ResendPasswordCodeCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user == null)
        {
            return new PasswordResetResponse(true, "If an account with this email exists, a password reset code has been sent.");
        }

        var code = codeService.GenerateRandomCode();
        var resetToken = new PasswordResetToken
        {
            UserId = user.Id,
            CodeHash = codeService.HashCode(code),
            ExpiresAt = DateTime.UtcNow.AddMinutes(15) // A new token gets a new expiry time.
        };

        await tokenRepository.AddAsync(resetToken);

        // await mailService.SendResetPasswordMailAsync(user.Email, $"{user.FirstName} {user.LastName}".Trim(), code);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new PasswordResetResponse(true, "If an account with this email exists, a password reset code has been sent.");
    }
}
