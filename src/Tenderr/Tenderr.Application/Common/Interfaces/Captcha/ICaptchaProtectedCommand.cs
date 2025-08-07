namespace Tenderr.Application.Common.Interfaces;

public interface ICaptchaProtectedCommand
{
    string CaptchaToken { get; }
}
