using Tenderr.Domain.Common;

namespace Tenderr.Domain.Entities;

public class UserSettings : BaseEntity
{
    public string Language { get; set; } = "en-US"; // Default language
    public string TimeZone { get; set; } = "UTC"; // Default time zone
    public bool DarkMode { get; set; } = false; // Default dark mode setting
    public bool NotificationsEnabled { get; set; } = true;
    public Guid DefaultAccountId { get; set; }

    public Guid UserId { get; set; } // Foreign key to User
    public User User { get; set; } = null!; 
}
