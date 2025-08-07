using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tenderr.Domain.Entities;
using Tenderr.Domain.ValueObjects;

namespace Tenderr.Persistence.Configurations;

public class OrganizationProfileConfiguration : BaseEntityConfiguration<OrganizationProfile>
{
    public override void Configure(EntityTypeBuilder<OrganizationProfile> builder)
    {
        base.Configure(builder);

        builder.Property(p => p.Description)
            .HasMaxLength(2000);

        builder.Property(p => p.BannerUrl)
            .HasConversion(
                url => url != null ? url.Value : null, 
                value => !string.IsNullOrEmpty(value) ? Url.Create(value) : null
            )
            .HasMaxLength(2048);

        builder.HasMany(p => p.Urls)
            .WithOne(u => u.OrganizationProfile)
            .HasForeignKey(u => u.OrganizationProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        // EF Core 7+ can map to the private field `_urls` to allow the read-only public property
        builder.Navigation(p => p.Urls).HasField("_urls").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}