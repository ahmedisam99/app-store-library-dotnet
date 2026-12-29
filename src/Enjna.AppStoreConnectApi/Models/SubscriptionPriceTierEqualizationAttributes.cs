using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Subscription Price Tier Equalizations resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/subscriptionpricetierequalization/attributes-data.dictionary"/>
public sealed class SubscriptionPriceTierEqualizationAttributes
{
    /// <summary>
    /// The equalized tiers, one entry for each territory other than the one you started from.
    /// </summary>
    [JsonPropertyName("equalizedPrices")]
    public SubscriptionEqualizedPriceTiersForTerritory[]? EqualizedPrices { get; set; }
}
