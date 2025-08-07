using MediatR;
using Microsoft.AspNetCore.Identity;
using Tenderr.Application.Common.Interfaces.Auth;
using Tenderr.Contracts.Auth;
using Tenderr.Domain.Entities;

namespace Tenderr.Application.UserManagement.LoginUser;

public class LoginUserCommandHandler(
    UserManager<User> userManager,
    ITokenService tokenService) : IRequestHandler<LoginUserCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user == null)
        {
            return new AuthResponse(
                IsSuccess: false,
                UserId: string.Empty,
                Message: "Invalid email or password."
            );
        }

        var isPasswordValid = await userManager.CheckPasswordAsync(user, request.Password);
        if (!isPasswordValid)
        {
            return new AuthResponse(
                IsSuccess: false,
                UserId: string.Empty,
                Message: "Invalid email or password."
            );
        }

        var accessToken = await tokenService.GenerateAccessTokenAsync(user);
        var refreshToken = await tokenService.GenerateRefreshToken(user);

        return new AuthResponse(
            IsSuccess: true,
            UserId: user.Id.ToString(),
            Message: "Login successful.",
            AccessToken: accessToken.Token,
            RefreshToken: refreshToken.Token,
            TokenExpiry: accessToken.ExpiryDate
        );
    }
}
