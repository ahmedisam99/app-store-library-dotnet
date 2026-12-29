using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Marketplace Search Details resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/marketplacesearchdetail/attributes-data.dictionary"/>
public sealed class MarketplaceSearchDetailAttributes
{
    /// <summary>
    /// The URL of the sitemap that lists the pages of your apps.
    /// </summary>
    [JsonPropertyName("catalogUrl")]
    public string? CatalogUrl { get; set; }
}
