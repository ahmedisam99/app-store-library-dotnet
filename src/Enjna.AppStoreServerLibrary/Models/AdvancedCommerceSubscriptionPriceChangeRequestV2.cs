using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// The version 2 request body you use to change the price of an auto-renewable subscription.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/subscriptionpricechangerequest"/>
public sealed class AdvancedCommerceSubscriptionPriceChangeRequestV2 : AdvancedCommerceRequest
{
    /// <summary>
    /// The currency of the prices.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// One or more SKUs and the changed price for each SKU.
    /// </summary>
    [JsonPropertyName("items")]
    public required AdvancedCommerceSubscriptionPriceChangeItemV2[] Items { get; set; }

    /// <summary>
    /// The App Store storefront of the subscription.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storefront")]
    public string? Storefront { get; set; }
}
