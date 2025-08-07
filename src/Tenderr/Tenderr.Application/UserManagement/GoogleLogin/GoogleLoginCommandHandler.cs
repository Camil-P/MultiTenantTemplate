using MediatR;
using Microsoft.AspNetCore.Identity;
using Tenderr.Application.Common.Interfaces.Auth;
using Tenderr.Contracts.Auth;
using Tenderr.Domain.Entities;

namespace Tenderr.Application.UserManagement.GoogleLogin;

public class GoogleLoginCommandHandler(
    UserManager<User> userManager,
    ITokenService tokenService) : IRequestHandler<GoogleLoginCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(GoogleLoginCommand request, CancellationToken cancellationToken)
    {
        // Check if user exists by email
        var user = await userManager.FindByEmailAsync(request.Email);
        
        if (user == null)
        {
            // Create new user
            var newUser = new User
            {
                UserName = request.Email,
                Email = request.Email,
                EmailConfirmed = true, // Google users have confirmed emails
                FirstName = GetFirstName(request.Name),
                LastName = GetLastName(request.Name),
                GoogleId = request.GoogleId,
                UpdatedAt = DateTime.UtcNow 
            };

            var createResult = await userManager.CreateAsync(newUser);
            if (!createResult.Succeeded)
            {
                return new AuthResponse(
                    IsSuccess: false,
                    UserId: string.Empty,
                    Message: "Failed to create user account."
                );
            }

            user = newUser;
        }
        else
        {
            // Update existing user with Google ID if not already set
            if (string.IsNullOrEmpty(user.GoogleId))
            {
                user.GoogleId = request.GoogleId;
                user.UpdatedAt = DateTime.UtcNow;
                await userManager.UpdateAsync(user);
            }
        }

        // Generate tokens
        var accessToken = await tokenService.GenerateAccessTokenAsync(user);
        var refreshToken = await tokenService.GenerateRefreshToken(user);

        return new AuthResponse(
            IsSuccess: true,
            UserId: user.Id.ToString(),
            Message: "Google login successful.",
            AccessToken: accessToken.Token,
            RefreshToken: refreshToken.Token,
            TokenExpiry: accessToken.ExpiryDate
        );
    }

    private static string GetFirstName(string fullName)
    {
        if (string.IsNullOrEmpty(fullName))
        {
            return string.Empty;
        }

        var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length > 0 ? parts[0] : string.Empty;
    }

    private static string GetLastName(string fullName)
    {
        if (string.IsNullOrEmpty(fullName))
        {
            return string.Empty;
        }

        var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length > 1 ? string.Join(" ", parts[1..]) : string.Empty;
    }
}
