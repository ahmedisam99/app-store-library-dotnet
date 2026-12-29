using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that adds the search details of an alternative app
/// marketplace.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/marketplacesearchdetailcreaterequest/data-data.dictionary"/>
public sealed class MarketplaceSearchDetailCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>marketplaceSearchDetails</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "marketplaceSearchDetails";

    /// <summary>
    /// The attributes to set. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required MarketplaceSearchDetailCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required MarketplaceSearchDetailCreateRequestDataRelationships Relationships { get; set; }
}
