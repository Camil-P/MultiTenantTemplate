using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tenderr.Domain.Entities;

public class RefreshToken
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Token { get; set; } = null!;

    public DateTime ExpiryTime { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? RevokedAt { get; set; }

    public string? ReplacedByToken { get; set; }

    // Used to identify the device/browser where the token was issued
    public string? DeviceInfo { get; set; }

    public string? IpAddress { get; set; }

    public bool IsExpired => DateTime.UtcNow >= ExpiryTime;

    public bool IsActive => RevokedAt == null && !IsExpired;

    // Foreign key to User
    public Guid UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public User User { get; set; } = null!;
}
