using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// The version 2 request body for requesting a refund for a transaction.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/requestrefundrequest"/>
public sealed class AdvancedCommerceRequestRefundRequestV2 : AdvancedCommerceRequest
{
    /// <summary>
    /// The currency of the transaction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// The item to refund.
    /// </summary>
    [JsonPropertyName("refundItem")]
    public required AdvancedCommerceRequestRefundItem RefundItem { get; set; }

    /// <summary>
    /// Whether the App Store asks you for consumption data to help inform the refund decision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("refundRiskingPreference")]
    public bool? RefundRiskingPreference { get; set; }

    /// <summary>
    /// The App Store storefront of the transaction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storefront")]
    public string? Storefront { get; set; }
}
