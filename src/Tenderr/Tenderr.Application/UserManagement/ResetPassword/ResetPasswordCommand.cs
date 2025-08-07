using MediatR;
using Tenderr.Contracts.Auth;

namespace Tenderr.Application.UserManagement.ResetPassword;

public record ResetPasswordCommand(
    string Email,
    string Code,
    string NewPassword,
    string ConfirmNewPassword) : IRequest<PasswordResetResponse>;
