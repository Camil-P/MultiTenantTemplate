using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tenderr.Domain.Entities;

namespace Tenderr.Persistence.Configurations;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Token)
            .IsRequired()
            .HasMaxLength(512); // Long enough for a Base64 encoded 64-byte token

        builder.Property(r => r.ExpiryTime)
            .IsRequired();

        builder.Property(r => r.CreatedAt)
            .IsRequired()
            .ValueGeneratedOnAdd();

        builder.Property(r => r.RevokedAt)
            .IsRequired(false);

        builder.Property(r => r.ReplacedByToken)
            .IsRequired(false)
            .HasMaxLength(512);

        builder.Property(r => r.DeviceInfo)
            .IsRequired(false)
            .HasMaxLength(1024);

        builder.Property(r => r.IpAddress)
            .IsRequired(false)
            .HasMaxLength(45); // Long enough for IPv6 addresses

        // Define relationship with User
        builder.HasOne(r => r.User)
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Index for fast token lookups
        builder.HasIndex(r => r.Token);

        // Index for finding active tokens by user
        builder.HasIndex(r => new { r.UserId, r.RevokedAt, r.ExpiryTime });
    }
}
