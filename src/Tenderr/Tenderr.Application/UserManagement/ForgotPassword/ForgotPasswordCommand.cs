using MediatR;
using Tenderr.Contracts.Auth;

namespace Tenderr.Application.UserManagement.ForgotPassword;

public record ForgotPasswordCommand(string Email) : IRequest<PasswordResetResponse>;

