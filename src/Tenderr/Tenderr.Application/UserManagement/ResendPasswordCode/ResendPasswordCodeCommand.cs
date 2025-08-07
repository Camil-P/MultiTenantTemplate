using MediatR;
using Tenderr.Contracts.Auth;

namespace Tenderr.Application.UserManagement.ResendPasswordCode;

public record ResendPasswordCodeCommand(string Email) : IRequest<PasswordResetResponse>;

