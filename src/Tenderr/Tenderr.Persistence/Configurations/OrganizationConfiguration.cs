using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tenderr.Domain.Entities;
using Tenderr.Domain.ValueObjects;

namespace Tenderr.Persistence.Configurations;

public class OrganizationConfiguration : BaseEntityConfiguration<Organization>
{
    public override void Configure(EntityTypeBuilder<Organization> builder)
    {
        base.Configure(builder);

        builder.Property(o => o.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.LogoUrl)
            .HasConversion(
                url => url != null ? url.Value : null,
                value => !string.IsNullOrEmpty(value) ? Url.Create(value) : null
            )
            .HasMaxLength(2048);

        builder.Property(o => o.Tagline)
            .HasMaxLength(255);

        builder.Property(o => o.IsVerified)
            .IsRequired();

        builder.Property(o => o.Type)
            .IsRequired();

        builder.Property(o => o.ProfileId)
            .IsRequired();
            
        builder.HasOne(o => o.Profile)
            .WithOne(p => p.Organization)
            .HasForeignKey<OrganizationProfile>(p => p.OrganizationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}