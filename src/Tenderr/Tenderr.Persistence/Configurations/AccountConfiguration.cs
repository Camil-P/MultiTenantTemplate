using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tenderr.Domain.Entities;
using Tenderr.Domain.ValueObjects;

namespace Tenderr.Persistence.Configurations;

public class AccountConfiguration : BaseEntityConfiguration<Account>
{
    public override void Configure(EntityTypeBuilder<Account> builder)
    {
        base.Configure(builder);

        builder.Property(a => a.Email)
            .IsRequired()
            .HasMaxLength(320)
            .HasConversion(
                v => v.Value, 
                v => Email.Create(v)
            );

        builder.Property(a => a.PhoneNumber)
            .HasMaxLength(15)
            .HasConversion(
                v => v != null ? v.Value : null,
                v => !string.IsNullOrEmpty(v) ? PhoneNumber.Create(v) : null
            );

        builder.Property(a => a.FullName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.AccountType)
            .IsRequired();


        builder.Property(p => p.AvatarImageUrl)
            .HasConversion(
                url => url != null ? url.Value : null, 
                value => !string.IsNullOrEmpty(value) ? Url.Create(value) : null
            )
            .HasMaxLength(2048);

        builder.Property(p => p.AvatarVideoUrl)
            .HasConversion(
                url => url != null ? url.Value : null, 
                value => !string.IsNullOrEmpty(value) ? Url.Create(value) : null
            )
            .HasMaxLength(2048);

        builder.Property(a => a.JobTitle)
            .HasMaxLength(100);

        builder.Property(a => a.IsActive)
            .IsRequired();
        
        builder
            .HasOne(a => a.User)
            .WithMany(u => u.Accounts)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder
            .HasOne(a => a.Organization)
            .WithMany(o => o.Members)
            .HasForeignKey(a => a.OrganizationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
