namespace Tenderr.Infrastructure.Mail;

public class PostmarkSettings
{
    public const string SectionName = "Postmark";

    public string ApiKey { get; init; } = null!;
    public string FromAddress { get; init; } = null!;
}
