using Microsoft.EntityFrameworkCore;
using Tenderr.Domain.Entities;
using Tenderr.Persistence;

namespace Tenderr.Infrastructure.Auth.Repository;

public class RefreshTokenRepository(TenderrDbContext dbContext) : IRefreshTokenRepository
{
    public async Task<RefreshToken?> GetByTokenAsync(string token) =>
        await dbContext.Set<RefreshToken>()
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.Token == token);

    public async Task<IEnumerable<RefreshToken>> GetUserActiveTokensAsync(Guid userId) =>
        await dbContext.Set<RefreshToken>()
            .Where(rt => rt.UserId == userId && rt.RevokedAt == null && rt.ExpiryTime > DateTime.UtcNow)
            .ToListAsync();

    public async Task AddAsync(RefreshToken refreshToken)
    {
        await dbContext.Set<RefreshToken>().AddAsync(refreshToken);
        await dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(RefreshToken refreshToken)
    {
        dbContext.Set<RefreshToken>().Update(refreshToken);
        await dbContext.SaveChangesAsync();
    }

    public async Task RevokeAsync(string token, string? replacedByToken = null)
    {
        var refreshToken = await GetByTokenAsync(token);
        if (refreshToken != null)
        {
            refreshToken.RevokedAt = DateTime.UtcNow;
            refreshToken.ReplacedByToken = replacedByToken;

            await UpdateAsync(refreshToken);
        }
    }

    public async Task RevokeAllUserTokensAsync(Guid userId, string? exceptToken = null)
    {
        var activeTokens = await GetUserActiveTokensAsync(userId);

        foreach (var token in activeTokens)
        {
            if (exceptToken != null && token.Token == exceptToken)
            {
                continue;
            }

            token.RevokedAt = DateTime.UtcNow;
        }

        await dbContext.SaveChangesAsync();
    }
}
