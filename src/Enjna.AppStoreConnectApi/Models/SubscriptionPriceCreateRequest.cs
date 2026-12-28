using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to schedule what a subscription costs in one territory.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/subscriptionpricecreaterequest"/>
public sealed class SubscriptionPriceCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required SubscriptionPriceCreateRequestData Data { get; set; }

    /// <summary>
    /// The price tiers the <c>additionalPriceTiers</c> relationship of this request points at.
    /// </summary>
    [JsonPropertyName("included")]
    public SubscriptionPriceTierInlineCreate[]? Included { get; set; }
}
