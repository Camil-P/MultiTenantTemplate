using MediatR;
using Microsoft.AspNetCore.Identity;
using Tenderr.Application.Common.Interfaces.Persistence;
using Tenderr.Application.Common.Interfaces.Persistence.Design;
using Tenderr.Application.Common.Interfaces.Util;
using Tenderr.Contracts.Auth;
using Tenderr.Domain.Entities;

namespace Tenderr.Application.UserManagement.ResetPassword;

public class ResetPasswordCommandHandler(
    UserManager<User> userManager,
    IPasswordResetTokenRepository tokenRepository,
    IUnitOfWork unitOfWork,
    ICodeService codeService)
    : IRequestHandler<ResetPasswordCommand, PasswordResetResponse>
{
    public async Task<PasswordResetResponse> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        if (request.NewPassword != request.ConfirmNewPassword)
        {
            return new PasswordResetResponse(false, "Passwords do not match.");
        }

        var user = await userManager.FindByEmailAsync(request.Email);
        if (user == null)
        {
            return new PasswordResetResponse(false, "Invalid code or email.");
        }

        var storedToken = await tokenRepository.FindValidCodeByUserAsync(user.Id);
        if (storedToken == null || storedToken.CodeHash != codeService.HashCode(request.Code))
        {
            return new PasswordResetResponse(false, "Invalid or expired code.");
        }

        var identityToken = await userManager.GeneratePasswordResetTokenAsync(user);
        var result = await userManager.ResetPasswordAsync(user, identityToken, request.NewPassword);

        if (!result.Succeeded)
        {
            return new PasswordResetResponse(false, "Failed to reset password. Please try again.");
        }

        storedToken.UsedAt = DateTime.UtcNow;
        tokenRepository.Update(storedToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new PasswordResetResponse(true, "Your password has been reset successfully.");
    }
}
