using Tenderr.Application.Common.Interfaces.Persistence.Design;
using Tenderr.Domain.Entities;

namespace Tenderr.Application.Common.Interfaces.Persistence;

public interface IEmailVerificationRepository : IRepositoryBase<EmailVerification>
{
    Task<EmailVerification?> FindValidCodeByUserAsync(Guid userId);
}
