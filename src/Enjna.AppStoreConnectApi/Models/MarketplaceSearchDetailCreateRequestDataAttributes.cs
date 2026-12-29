using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that adds the search details of an alternative app
/// marketplace.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/marketplacesearchdetailcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class MarketplaceSearchDetailCreateRequestDataAttributes
{
    /// <summary>
    /// The URL of the root sitemap that lists the pages of your apps, such as
    /// <c>https://example.com/sitemap.xml</c>. The pages have to be on the same host, which has to
    /// be on your alternative distribution domain. This attribute is required.
    /// </summary>
    [JsonPropertyName("catalogUrl")]
    public required string CatalogUrl { get; set; }
}
