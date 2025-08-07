using MediatR;
using Microsoft.AspNetCore.Identity;
using Tenderr.Domain.Entities;

namespace Tenderr.Application.UserManagement.ChangePassword;

public class ChangePasswordCommandHandler(
    UserManager<User> userManager) : IRequestHandler<ChangePasswordCommand, ChangePasswordResponse>
{
    public async Task<ChangePasswordResponse> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        
        var user = await userManager.FindByIdAsync(request.UserId);
        if (user == null)
        {
            return new ChangePasswordResponse(
                IsSuccess: false,
                Message: "User not found."
            );
        }

        var isCurrentPasswordValid = await userManager.CheckPasswordAsync(user, request.CurrentPassword);
        if (!isCurrentPasswordValid)
        {
            return new ChangePasswordResponse(
                IsSuccess: false,
                Message: "Current password is incorrect."
            );
        }

        var result = await userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
        
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return new ChangePasswordResponse(
                IsSuccess: false,
                Message: $"Failed to change password: {errors}"
            );
        }

        return new ChangePasswordResponse(
            IsSuccess: true,
            Message: "Password changed successfully."
        );
    }
}
