using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using Tenderr.Infrastructure.Captcha;

public class GoogleRecaptchaService(
    IHttpClientFactory httpClientFactory,
    IOptions<RecaptchaSettings> settings)
    : ICaptchaService
{
    private readonly HttpClient _httpClient = httpClientFactory.CreateClient("Recaptcha");
    private readonly RecaptchaSettings _settings = settings.Value;

    public async Task<bool> VerifyAsync(string token, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(token))
        {
            return false;
        }

        try
        {
            var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "secret", _settings.SecretKey },
                { "response", token }
            });

            var response = await _httpClient.PostAsync(_settings.VerifyUrl, content, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            var verificationResponse = await response.Content.ReadFromJsonAsync<RecaptchaVerificationResponse>(cancellationToken: cancellationToken);

            if (verificationResponse is null || !verificationResponse.Success)
            {
                return false;
            }

            // For reCAPTCHA v3, also check the score.
            if (verificationResponse.Score < _settings.ScoreThreshold)
            {
                return false;
            }

            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    // Private DTO for deserializing the response from Google's API
    private class RecaptchaVerificationResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("score")]
        public float Score { get; set; }

        [JsonPropertyName("action")]
        public string Action { get; set; } = string.Empty;

        [JsonPropertyName("challenge_ts")]
        public DateTime ChallengeTimestamp { get; set; }

        [JsonPropertyName("hostname")]
        public string Hostname { get; set; } = string.Empty;

        [JsonPropertyName("error-codes")]
        public List<string>? ErrorCodes { get; set; }
    }
}
