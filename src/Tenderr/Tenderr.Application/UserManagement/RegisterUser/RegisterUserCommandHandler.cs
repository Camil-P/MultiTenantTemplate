using MediatR;
using Microsoft.AspNetCore.Identity;
using Tenderr.Application.Common.Interfaces.Auth;
using Tenderr.Application.Common.Interfaces.Persistence.Design;
using Tenderr.Contracts.Auth;
using Tenderr.Domain.Entities;
using Tenderr.Domain.Events;

namespace Tenderr.Application.UserManagement.RegisterUser;

public class RegisterUserCommandHandler(
    UserManager<User> userManager,
    IUnitOfWork unitOfWork,
    ITokenService tokenService) : IRequestHandler<RegisterUserCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var existingUser = await userManager.FindByEmailAsync(request.Email);
        if (existingUser != null)
        {
            return new AuthResponse(
                IsSuccess: false,
                UserId: string.Empty,
                Message: "A user with this email already exists."
            );
        }

        var user = new User
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            EmailConfirmed = false
        };

        var result = await userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            return new AuthResponse(
                IsSuccess: false,
                UserId: string.Empty,
                Message: $"Registration failed: {errors}"
            );
        }

        user.AddDomainEvent(new UserRegisteredEvent(user.Id, user.Email, user.FirstName, user.LastName,
            user.CreatedAt));

        var accessToken = await tokenService.GenerateAccessTokenAsync(user);
        var refreshToken = await tokenService.GenerateRefreshToken(user);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthResponse(
            IsSuccess: true,
            UserId: user.Id.ToString(),
            Message: "User registered successfully.",
            AccessToken: accessToken.Token,
            RefreshToken: refreshToken.Token,
            TokenExpiry: accessToken.ExpiryDate
        );
    }
}
