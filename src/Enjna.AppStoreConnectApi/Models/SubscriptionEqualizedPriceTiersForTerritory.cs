using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The equalized price tiers of one territory.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/subscriptionequalizedpricetiersforterritory"/>
public sealed class SubscriptionEqualizedPriceTiersForTerritory
{
    /// <summary>
    /// The three-letter code of the territory.
    /// </summary>
    [JsonPropertyName("territoryId")]
    public string? TerritoryId { get; set; }

    /// <summary>
    /// The resource ID of the price point that sets the price of the first tier.
    /// </summary>
    [JsonPropertyName("basePricePointId")]
    public string? BasePricePointId { get; set; }

    /// <summary>
    /// The tiers after the first one.
    /// </summary>
    [JsonPropertyName("additionalPriceTiers")]
    public ProposedSubscriptionPriceTier[]? AdditionalPriceTiers { get; set; }
}
