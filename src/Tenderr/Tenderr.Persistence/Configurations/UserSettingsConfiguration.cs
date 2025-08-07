using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tenderr.Domain.Entities;

namespace Tenderr.Persistence.Configurations;

public class UserSettingsConfiguration : BaseEntityConfiguration<UserSettings>
{
    public override void Configure(EntityTypeBuilder<UserSettings> builder)
    {
        base.Configure(builder);

        builder.Property(u => u.Language)
            .IsRequired()
            .HasMaxLength(10)
            .HasDefaultValue("en-US");

        builder.Property(u => u.TimeZone)
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue("UTC");

        builder.Property(u => u.DarkMode)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(u => u.NotificationsEnabled)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(u => u.DefaultAccountId)
            .IsRequired();

        builder.HasOne(u => u.User)
            .WithOne(u => u.Settings)
            .HasForeignKey<UserSettings>(u => u.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}