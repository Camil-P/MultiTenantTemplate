using Tenderr.Domain.Common;
using Tenderr.Domain.Enums;
using Tenderr.Domain.ValueObjects;

namespace Tenderr.Domain.Entities;

public class Account : DomainEventsBaseEntity
{
    public AccountRole AccountRole { get; set; }
    public Email Email { get; set; } = null!;
    public PhoneNumber? PhoneNumber { get; set; }
    public string FullName { get; set; } = null!;
    public AccountType AccountType { get; set; } = AccountType.Personal;
    public Url? AvatarImageUrl { get; set; }
    public Url? AvatarVideoUrl { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public bool IsActive { get; set; }

    public User User { get; set; } = null!;
    public Guid UserId { get; set; }
    
    public Organization Organization { get; set; } = null!;
    public Guid OrganizationId { get; set; }
}
