using Microsoft.EntityFrameworkCore;
using Tenderr.Application.Common.Interfaces.Persistence;
using Tenderr.Domain.Entities;
using Tenderr.Persistence.Common;

namespace Tenderr.Persistence.Repositories;

public class PasswordResetTokenRepository(TenderrDbContext dbContext) 
    : RepositoryBase<PasswordResetToken>(dbContext), IPasswordResetTokenRepository
{
    private readonly TenderrDbContext _dbContext = dbContext;

    public async Task<PasswordResetToken?> FindValidCodeByUserAsync(Guid userId) =>
        await _dbContext.PasswordResetTokens
            .Where(v => v.UserId == userId && v.UsedAt == null && v.ExpiresAt > DateTime.UtcNow)
            .OrderByDescending(v => v.CreatedAt)
            .FirstOrDefaultAsync();
}
