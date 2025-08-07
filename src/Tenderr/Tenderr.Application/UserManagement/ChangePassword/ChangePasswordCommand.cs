using MediatR;

namespace Tenderr.Application.UserManagement.ChangePassword;

public record ChangePasswordCommand(
    string UserId,
    string CurrentPassword,
    string NewPassword,
    string ConfirmNewPassword
) : IRequest<ChangePasswordResponse>;
