using System.Text.Json.Serialization;
using Enjna.AppStoreServerLibrary.Models.Enums;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// The version 2 request data your app provides to make changes to an auto-renewable subscription.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/subscriptionmodifyinapprequest"/>
public sealed class AdvancedCommerceSubscriptionModifyInAppRequestV2 : AdvancedCommerceInAppRequest
{
    /// <summary>
    /// Creates a request with the operation and version that Apple requires for this type.
    /// </summary>
    public AdvancedCommerceSubscriptionModifyInAppRequestV2()
    {
        Operation = "MODIFY_SUBSCRIPTION";
        Version = "2";
    }

    /// <summary>
    /// The items to change.
    /// </summary>
    [JsonPropertyName("changeItems")]
    public required AdvancedCommerceSubscriptionModifyChangeItemV2[] ChangeItems { get; set; }

    /// <summary>
    /// The currency of the prices.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; set; }

    /// <summary>
    /// The new name of the subscription that customers see. Maximum length: 30 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; set; }

    /// <summary>
    /// When the changes go into effect. Adding seats needs to go into effect immediately.
    /// </summary>
    [JsonPropertyName("effective")]
    public required AdvancedCommerceEffective Effective { get; set; }

    /// <summary>
    /// The App Store storefront of the subscription.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storefront")]
    public string? Storefront { get; set; }

    /// <summary>
    /// The transaction identifier of the subscription to change.
    /// </summary>
    [JsonPropertyName("transactionId")]
    public required string TransactionId { get; set; }
}
