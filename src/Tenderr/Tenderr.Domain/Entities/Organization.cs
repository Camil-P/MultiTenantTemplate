using Tenderr.Domain.Common;
using Tenderr.Domain.Enums;
using Tenderr.Domain.ValueObjects;

namespace Tenderr.Domain.Entities;

public class Organization : DomainEventsBaseEntity
{
    public string Name { get; set; } = null!;
    public OrganizationType Type { get; set; }
    public Url? LogoUrl { get; set; }
    public string Tagline { get; set; } = string.Empty;
    public bool IsVerified { get; set; }
    
    public List<Account> Members { get; set; } = [];
    public OrganizationProfile Profile { get; set; } = new();
    public Guid ProfileId { get; set; }
}
