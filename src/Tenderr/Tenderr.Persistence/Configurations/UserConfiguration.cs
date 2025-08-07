using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tenderr.Domain.Entities;

namespace Tenderr.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(e => e.FirstName)
            .HasMaxLength(50)
            .IsRequired();
        builder.Property(e => e.LastName)
            .HasMaxLength(50)
            .IsRequired();
        builder.Property(e => e.CreatedAt)
            .IsRequired();
        builder.Property(e => e.UpdatedAt)
            .IsRequired()
            .ValueGeneratedOnUpdate();
        builder.Property(e => e.IsVerified)
            .IsRequired()
            .HasDefaultValue(false);
        builder.Property(e => e.LastLoginAt)
            .IsRequired(false);

        // Configure GoogleId property
        builder.Property(e => e.GoogleId)
            .HasMaxLength(100)
            .IsRequired(false);

        // Configure RefreshTokens relationship - inverse navigation
        builder.HasMany(u => u.RefreshTokens)
            .WithOne(r => r.User)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(u => u.EmailVerifications)
            .WithOne(e => e.User)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
