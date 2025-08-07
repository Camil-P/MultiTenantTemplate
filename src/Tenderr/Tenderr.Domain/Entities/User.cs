using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using Tenderr.Domain.Common;

namespace Tenderr.Domain.Entities;

public class User : IdentityUser<Guid>, IHasDomainEvents
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public bool IsVerified { get; set; }
    public string? GoogleId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }

    // One-to-many relationship with RefreshTokens
    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];

    public UserSettings Settings { get; set; } = new();
    public Guid SettingsId { get; set; }
    
    public ICollection<Account> Accounts { get; set; } = [];
    public ICollection<EmailVerification> EmailVerifications { get; set; } = new List<EmailVerification>();
    public ICollection<PasswordResetToken> PasswordResetTokens { get; set; } = new List<PasswordResetToken>();
    
    [NotMapped]
    private readonly List<IDomainEvent> _domainEvents = [];
    
    [NotMapped]
    public IReadOnlyCollection<IDomainEvent> DomainEvents 
        => _domainEvents.AsReadOnly();

    public void AddDomainEvent(IDomainEvent domainEvent) 
        => _domainEvents.Add(domainEvent);

    public void ClearDomainEvents() 
        => _domainEvents.Clear();
}
