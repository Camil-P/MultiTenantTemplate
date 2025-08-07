using MediatR;
using Tenderr.Contracts.Auth;

namespace Tenderr.Application.UserManagement.RegisterUser;

public record RegisterUserCommand(
    string Email,
    string Password,
    string ConfirmPassword,
    string FirstName,
    string LastName
) : IRequest<AuthResponse>;

//TODO: Add this
// public record RegisterUserCommand(
//     string Email,
//     string Password,
//     ...
//     string CaptchaToken // Property from the interface
// ) : IRequest<Guid>, ICaptchaProtectedCommand;
