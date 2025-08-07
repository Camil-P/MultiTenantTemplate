using MediatR;
using Microsoft.AspNetCore.Identity;
using Tenderr.Application.Common.Interfaces.Persistence;
using Tenderr.Application.Common.Interfaces.Util;
using Tenderr.Contracts.Auth;
using Tenderr.Domain.Entities;

namespace Tenderr.Application.UserManagement.VerifyEmail;


public class VerifyEmailCommandHandler(
    UserManager<User> userManager,
    ICodeService codeService,
    IEmailVerificationRepository repository) 
    : IRequestHandler<VerifyEmailCommand, VerificationResponse>
{
    public async Task<VerificationResponse> Handle(VerifyEmailCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user == null)
        {
            return new VerificationResponse(false, "User not found.");
        }

        if (user.EmailConfirmed)
        {
            return new VerificationResponse(false, "This email address has already been verified.");
        }

        var verification = await repository.FindValidCodeByUserAsync(user.Id);

        if (verification == null)
        {
            return new VerificationResponse(false, "Invalid or expired verification code. Please request a new one.");
        }

        // Hash the provided code and compare it to the one in the database.
        var codeHash = codeService.HashCode(request.Code);
        if (verification.CodeHash != codeHash)
        {
            return new VerificationResponse(false, "Invalid verification code.");
        }

        // Mark the user as verified and the code as used.
        user.EmailConfirmed = true;
        verification.UsedAt = DateTime.UtcNow;

        var result = await userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            return new VerificationResponse(false, "An error occurred while verifying your email. Please try again.");
        }

        return new VerificationResponse(true, "Email verified successfully. You can now log in.");
    }
}
