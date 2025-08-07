using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tenderr.Domain.Entities;
using Tenderr.Domain.ValueObjects;

namespace Tenderr.Persistence.Configurations;

public class OrganizationProfileUrlConfiguration : BaseEntityConfiguration<OrganizationProfileUrl>
{
    public override void Configure(EntityTypeBuilder<OrganizationProfileUrl> builder)
    {
        builder.HasOne(u => u.OrganizationProfile)
               .WithMany(p => p.Urls) 
               .HasForeignKey(u => u.OrganizationProfileId)
               .IsRequired();
        
        // Use the Value Converter for the Url Value Object
        builder.Property(u => u.Url)
            .IsRequired()
            .HasConversion(url => url.Value, value => Url.Create(value))
            .HasMaxLength(2048);

        builder.HasIndex(u => new { u.OrganizationProfileId, u.Url }).IsUnique();
    }
}