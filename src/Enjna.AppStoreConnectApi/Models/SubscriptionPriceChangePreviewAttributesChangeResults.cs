using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The effect of a proposed price in one territory.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/subscriptionpricechangepreview/attributes-data.dictionary/changeresults-data.dictionary"/>
public sealed class SubscriptionPriceChangePreviewAttributesChangeResults
{
    /// <summary>
    /// How the proposed price compares with the current one.
    /// </summary>
    [JsonPropertyName("changeType")]
    public SubscriptionPriceChangeType? ChangeType { get; set; }

    /// <summary>
    /// The three-letter code of the territory.
    /// </summary>
    [JsonPropertyName("territoryId")]
    public string? TerritoryId { get; set; }
}
