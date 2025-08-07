using Tenderr.Domain.Common;
using Tenderr.Domain.ValueObjects;

namespace Tenderr.Domain.Entities;

public class OrganizationProfile : BaseEntity
{
    public string Description { get; set; } = string.Empty;
    public Url? BannerUrl { get; set; }

    private readonly List<OrganizationProfileUrl> _urls = [];
    public IReadOnlyCollection<OrganizationProfileUrl> Urls => _urls.AsReadOnly();

    public Guid OrganizationId { get; set; }
    public Organization Organization { get; set; } = null!;

    // Methods to manage the collection, enforcing invariants
    public void AddUrl(Url url)
    {
        ArgumentNullException.ThrowIfNull(url);

        if (_urls.Any(u => u.Url == url))
        {
            return;
        }
        _urls.Add(new OrganizationProfileUrl(url));
    }

    public void RemoveUrl(Url url)
    {
        var storedUrlToRemove = _urls.FirstOrDefault(u => u.Url == url);
        if (storedUrlToRemove != null)
        {
            _urls.Remove(storedUrlToRemove);
        }
    }
}