using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Subscription Price Change Previews resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/subscriptionpricechangepreview/attributes-data.dictionary"/>
public sealed class SubscriptionPriceChangePreviewAttributes
{
    /// <summary>
    /// The effect of the proposed price in each territory.
    /// </summary>
    [JsonPropertyName("changeResults")]
    public SubscriptionPriceChangePreviewAttributesChangeResults[]? ChangeResults { get; set; }
}
