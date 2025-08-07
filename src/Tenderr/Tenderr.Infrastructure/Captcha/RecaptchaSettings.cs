namespace Tenderr.Infrastructure.Captcha;

public class RecaptchaSettings
{
    public const string SectionName = "Recaptcha";
    public string SecretKey { get; set; } = string.Empty;
    public string VerifyUrl { get; set; } = "https://www.google.com/recaptcha/api/siteverify";

    // reCAPTCHA v3 returns a score from 0.0 to 1.0.
    // A higher score indicates a more likely human interaction.
    // You can adjust this threshold based on your needs.
    public float ScoreThreshold { get; set; } = 0.5f;
}