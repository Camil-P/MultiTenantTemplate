using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Tenderr.Application.Common.Interfaces.Auth;
using Tenderr.Domain.Entities;
using Tenderr.Infrastructure.Auth.Options;
using Tenderr.Infrastructure.Auth.Repository;

namespace Tenderr.Infrastructure.Auth;

public class TokenService(
    UserManager<User> userManager,
    IOptions<JwtSettings> jwtSettings,
    IRefreshTokenRepository refreshTokenRepository,
    TokenValidationParameters tokenValidationParameters)
    : ITokenService
{
    private readonly JwtSettings _jwtSettings = jwtSettings.Value;

    public async Task<TokenResult> GenerateAccessTokenAsync(User user)
    {
        try
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Email, user.Email!),
                new(ClaimTypes.Name, user.FirstName ?? string.Empty),
                new(ClaimTypes.Surname, user.LastName ?? string.Empty),
                new(ClaimTypes.Anonymous, user.IsVerified ? "true" : "false")
            };

            // Add user roles to claims
            var roles = await userManager.GetRolesAsync(user);
            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            // Create the JWT token using the shared validation parameters
            var credentials = new SigningCredentials(tokenValidationParameters.IssuerSigningKey,
                SecurityAlgorithms.HmacSha256);
            var expiry = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpiryMinutes);

            var token = new JwtSecurityToken(
                issuer: tokenValidationParameters.ValidIssuer,
                audience: tokenValidationParameters.ValidAudience,
                claims: claims,
                expires: expiry,
                signingCredentials: credentials
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return new TokenResult(tokenString, expiry, true);
        }
        catch (Exception ex)
        {
            return new TokenResult(string.Empty, DateTime.MinValue, false, ex.Message);
        }
    }

    public async Task<TokenResult> GenerateRefreshToken(User user, string? ipAddress = null, string? deviceInfo = null)
    {
        try
        {
            // Generate a cryptographically secure random token
            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            var tokenString = Convert.ToBase64String(randomBytes);

            var expiry = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays);

            // Create a new refresh token entity
            var refreshToken = new RefreshToken
            {
                Token = tokenString,
                ExpiryTime = expiry,
                UserId = user.Id,
                IpAddress = ipAddress,
                DeviceInfo = deviceInfo
            };

            // Save the token to the database
            await refreshTokenRepository.AddAsync(refreshToken);

            return new TokenResult(tokenString, expiry, true);
        }
        catch (Exception ex)
        {
            return new TokenResult(string.Empty, DateTime.MinValue, false, ex.Message);
        }
    }


    // Additional methods for token validation, refresh, etc. would go here
    public async Task<TokenResult> RefreshAccessTokenAsync(string refreshToken, string? ipAddress = null,
        string? deviceInfo = null)
    {
        try
        {
            // Get the refresh token from the repository
            var token = await refreshTokenRepository.GetByTokenAsync(refreshToken);

            if (token == null)
            {
                return new TokenResult(string.Empty, DateTime.MinValue, false, "Invalid refresh token");
            }

            // Check if the token is active
            if (!token.IsActive)
            {
                return new TokenResult(string.Empty, DateTime.MinValue, false,
                    token.IsExpired ? "Refresh token expired" : "Refresh token revoked");
            }

            // Implement refresh token rotation (optional but recommended)
            // Generate a new refresh token and revoke the old one
            var newRefreshTokenResult = await GenerateRefreshToken(token.User, ipAddress, deviceInfo);
            if (!newRefreshTokenResult.IsSuccess)
            {
                return newRefreshTokenResult;
            }

            // Revoke the old token and link it to the new one
            await refreshTokenRepository.RevokeAsync(refreshToken, newRefreshTokenResult.Token);

            // Generate a new access token
            var accessTokenResult = await GenerateAccessTokenAsync(token.User);
            if (!accessTokenResult.IsSuccess)
            {
                return accessTokenResult;
            }

            // Return both the new access token and refresh token
            return new TokenResult(
                accessTokenResult.Token,
                accessTokenResult.ExpiryDate,
                true,
                null,
                newRefreshTokenResult.Token,
                newRefreshTokenResult.ExpiryDate
            );
        }
        catch (Exception ex)
        {
            return new TokenResult(string.Empty, DateTime.MinValue, false, ex.Message);
        }
    }

    public async Task<bool> ValidateTokenAsync(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();

        // Use the injected validation parameters (see next point)
        // We clone the parameters to prevent any modifications to the singleton instance
        var validationParameters = tokenValidationParameters.Clone();

        var result = await tokenHandler.ValidateTokenAsync(token, validationParameters);

        return result.IsValid;
    }


    public async Task RevokeRefreshTokenAsync(string refreshToken)
        => await refreshTokenRepository.RevokeAsync(refreshToken);
}
