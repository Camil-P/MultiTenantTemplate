using Microsoft.EntityFrameworkCore;
using Tenderr.Application.Common.Interfaces.Persistence;
using Tenderr.Domain.Entities;
using Tenderr.Persistence.Common;

namespace Tenderr.Persistence.Repositories;

public class EmailVerificationRepository(TenderrDbContext dbContext) 
    : RepositoryBase<EmailVerification>(dbContext), IEmailVerificationRepository
{
    private readonly TenderrDbContext _dbContext = dbContext;

    public async Task<EmailVerification?> FindValidCodeByUserAsync(Guid userId) =>
        await _dbContext.EmailVerifications
            .Where(v => v.UserId == userId && v.UsedAt == null && v.ExpiresAt > DateTime.UtcNow)
            .OrderByDescending(v => v.CreatedAt)
            .FirstOrDefaultAsync();
}
