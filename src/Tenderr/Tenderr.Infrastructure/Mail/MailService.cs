using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using PostmarkDotNet;
using Tenderr.Application.Common.Interfaces.Mail;

namespace Tenderr.Infrastructure.Mail;

public class MailService : IMailService
{
    private readonly PostmarkClient _postmarkClient;
    private readonly string _fromAddress;

    public MailService(IOptions<PostmarkSettings> postmarkOptions)
    {
        var settings = postmarkOptions.Value;
        _fromAddress = settings.FromAddress;
        _postmarkClient = new PostmarkClient(settings.ApiKey);
    }

    public async Task<bool> SendEmailAsync(string to, string subject, string body)
    {
        var message = new PostmarkMessage
        {
            To = to,
            From = _fromAddress,
            Subject = subject,
            HtmlBody = body,
            MessageStream = "outbound"
        };

        var sendResult = await _postmarkClient.SendMessageAsync(message);
        return sendResult.Status == PostmarkStatus.Success;
    }

    private async Task<string> PopulateTemplateAsync(string templateFile, params (string key, string value)[] replacements)
    {
        var templatePath = Path.Combine(AppContext.BaseDirectory, "Mail", "Templates", templateFile);
        var template = await File.ReadAllTextAsync(templatePath);
        foreach (var (key, value) in replacements)
        {
            template = template.Replace(key, value);
        }
        return template;
    }

    public async Task<bool> SendRegisterMailAsync(string to, string userName, string code, string date)
    {
        var subject = "Welcome to Tenderr!";
        var body = await PopulateTemplateAsync(
            "RegisterTemplate.html",
            ("{{name}}", userName),
            ("{{code}}", code),
            ("{{time}}", date)
        );
        return await SendEmailAsync(to, subject, body);
    }

    public async Task<bool> SendResetPasswordMailAsync(string to, string userName, string code)
    {
        var subject = "Reset Your Password";
        var body = await PopulateTemplateAsync(
            "ResetPasswordTemplate.html",
            ("{{name}}", userName),
            ("{{code}}", code)
        );
        return await SendEmailAsync(to, subject, body);
    }

    public async Task<bool> SendTwoFactorCodeMailAsync(string to, string userName, string code)
    {
        var subject = "Your 2FA Code";
        var body = await PopulateTemplateAsync(
            "TwoFactorAuthTemplate.html",
            ("{{code}}", code),
            ("{{name}}", userName)
        );
        return await SendEmailAsync(to, subject, body);
    }

    public async Task<bool> SendSuccessfulPasswordChangeMailAsync(string to, string userName)
    {
        var subject = "Password Change Successful";
        var body = await PopulateTemplateAsync(
            "SuccessfulPasswordChangeTemplate.html",
            ("{{name}}", userName)
        );
        return await SendEmailAsync(to, subject, body);
    }
}
