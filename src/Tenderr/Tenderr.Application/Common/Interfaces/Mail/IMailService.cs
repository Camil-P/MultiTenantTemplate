namespace Tenderr.Application.Common.Interfaces.Mail;

public interface IMailService
{
    Task<bool> SendEmailAsync(string to, string subject, string body);
    Task<bool> SendRegisterMailAsync(string to, string userName, string code, string date);
    Task<bool> SendResetPasswordMailAsync(string to, string userName, string code);
    Task<bool> SendTwoFactorCodeMailAsync(string to, string userName, string code);
    Task<bool> SendSuccessfulPasswordChangeMailAsync(string to, string userName);
}
