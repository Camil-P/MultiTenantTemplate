using Tenderr.Domain.Common;
using Tenderr.Domain.ValueObjects;

namespace Tenderr.Domain.Entities;

public class OrganizationProfileUrl : BaseEntity
{
    public Url Url { get; private set; } = null!;

    public Guid OrganizationProfileId { get; private set; }
    public OrganizationProfile OrganizationProfile { get; private set; } = null!;

    private OrganizationProfileUrl() {} // For EF Core

    public OrganizationProfileUrl(Url url) => Url = url;
}