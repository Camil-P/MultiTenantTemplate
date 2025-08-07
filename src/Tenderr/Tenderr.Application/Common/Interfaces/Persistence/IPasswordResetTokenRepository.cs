using Tenderr.Application.Common.Interfaces.Persistence.Design;
using Tenderr.Domain.Entities;

namespace Tenderr.Application.Common.Interfaces.Persistence;

public interface IPasswordResetTokenRepository : IRepositoryBase<PasswordResetToken>
{
    Task<PasswordResetToken?> FindValidCodeByUserAsync(Guid userId);
}
