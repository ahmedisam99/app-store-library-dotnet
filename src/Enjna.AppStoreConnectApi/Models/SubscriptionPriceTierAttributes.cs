using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Subscription Price Tiers resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/subscriptionpricetier/attributes-data.dictionary"/>
public sealed class SubscriptionPriceTierAttributes
{
    /// <summary>
    /// The lowest number of seats the tier applies to.
    /// </summary>
    [JsonPropertyName("minQuantity")]
    public int? MinQuantity { get; set; }
}
