using MediatR;
using Tenderr.Contracts.Auth;

namespace Tenderr.Application.UserManagement.LoginUser;

public record LoginUserCommand(
    string Email,
    string Password
) : IRequest<AuthResponse>;
