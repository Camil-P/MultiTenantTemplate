using Tenderr.Domain.Entities;

namespace Tenderr.Application.Common.Interfaces.Auth;

public interface ITokenService
{
    Task<TokenResult> GenerateAccessTokenAsync(User user);
    Task<TokenResult> GenerateRefreshToken(User user, string? ipAddress = null, string? deviceInfo = null);   
    Task<TokenResult> RefreshAccessTokenAsync(string refreshToken, string? ipAddress = null, string? deviceInfo = null);
    Task<bool> ValidateTokenAsync(string token);
    Task RevokeRefreshTokenAsync(string refreshToken);
}

public record TokenResult(
    string Token,
    DateTime ExpiryDate,
    bool IsSuccess,
    string? Error = null,
    string? RefreshToken = null,
    DateTime? RefreshTokenExpiryDate = null
);
