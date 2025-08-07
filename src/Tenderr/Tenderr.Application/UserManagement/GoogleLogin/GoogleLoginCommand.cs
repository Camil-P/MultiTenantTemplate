using MediatR;
using Tenderr.Contracts.Auth;

namespace Tenderr.Application.UserManagement.GoogleLogin;

public record GoogleLoginCommand(
    string Email,
    string Name,
    string GoogleId
) : IRequest<AuthResponse>;
