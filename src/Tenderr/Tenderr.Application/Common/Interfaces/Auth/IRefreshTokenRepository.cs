using Tenderr.Domain.Entities;

namespace Tenderr.Infrastructure.Auth.Repository;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByTokenAsync(string token);
    Task<IEnumerable<RefreshToken>> GetUserActiveTokensAsync(Guid userId);
    Task AddAsync(RefreshToken refreshToken);
    Task UpdateAsync(RefreshToken refreshToken);
    Task RevokeAsync(string token, string? replacedByToken = null);
    Task RevokeAllUserTokensAsync(Guid userId, string? exceptToken = null);
}
