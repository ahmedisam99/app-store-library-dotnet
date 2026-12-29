using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes the search details of an alternative app
/// marketplace.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/marketplacesearchdetailupdaterequest/data-data.dictionary"/>
public sealed class MarketplaceSearchDetailUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>marketplaceSearchDetails</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "marketplaceSearchDetails";

    /// <summary>
    /// The opaque resource ID of the search details to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required MarketplaceSearchDetailUpdateRequestDataAttributes Attributes { get; set; }
}
