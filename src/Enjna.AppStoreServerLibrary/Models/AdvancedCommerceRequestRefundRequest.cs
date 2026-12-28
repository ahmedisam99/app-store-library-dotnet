using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// The request body for requesting a refund for a transaction.
/// </summary>
/// <remarks>
/// This is version 1 of Apple's data type. For version 2, use <see cref="AdvancedCommerceRequestRefundRequestV2"/>.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/requestrefundrequestv1"/>
public sealed class AdvancedCommerceRequestRefundRequest : AdvancedCommerceRequest
{
    /// <summary>
    /// The currency of the transaction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// The items you're requesting refunds for.
    /// </summary>
    [JsonPropertyName("items")]
    public required AdvancedCommerceRequestRefundItem[] Items { get; set; }

    /// <summary>
    /// The customer's refund risking preference.
    /// </summary>
    [JsonPropertyName("refundRiskingPreference")]
    public required bool RefundRiskingPreference { get; set; }

    /// <summary>
    /// The App Store storefront of the transaction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storefront")]
    public string? Storefront { get; set; }
}
