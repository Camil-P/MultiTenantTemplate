namespace Tenderr.Infrastructure.Captcha;

public interface ICaptchaService
{
    Task<bool> VerifyAsync(string token, CancellationToken cancellationToken = default);
}