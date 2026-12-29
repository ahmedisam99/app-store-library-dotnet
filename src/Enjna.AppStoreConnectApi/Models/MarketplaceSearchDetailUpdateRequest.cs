using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to change the search details of an alternative app marketplace.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/marketplacesearchdetailupdaterequest"/>
public sealed class MarketplaceSearchDetailUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required MarketplaceSearchDetailUpdateRequestData Data { get; set; }
}
