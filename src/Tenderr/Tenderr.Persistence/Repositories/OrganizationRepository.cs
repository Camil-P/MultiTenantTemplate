using Tenderr.Application.Common.Interfaces.Persistence;
using Tenderr.Domain.Entities;
using Tenderr.Persistence.Common;

namespace Tenderr.Persistence.Repositories;

public class OrganizationRepository(TenderrDbContext dbContext) : RepositoryBase<Organization>(dbContext), IOrganizationRepository
{
    
}
