using System.Text.Json.Serialization;
using Enjna.AppStoreServerLibrary.Models.Enums;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// The version 2 request data your app provides when a customer purchases an auto-renewable subscription.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/subscriptioncreaterequest"/>
public sealed class AdvancedCommerceSubscriptionCreateRequestV2 : AdvancedCommerceInAppRequest
{
    /// <summary>
    /// Creates a request with the operation and version that Apple requires for this type.
    /// </summary>
    public AdvancedCommerceSubscriptionCreateRequestV2()
    {
        Operation = "CREATE_SUBSCRIPTION";
        Version = "2";
    }

    /// <summary>
    /// The currency of the prices.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; set; }

    /// <summary>
    /// The name of the subscription that customers see. Maximum length: 30 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; set; }

    /// <summary>
    /// The items that make up the subscription.
    /// </summary>
    [JsonPropertyName("items")]
    public required AdvancedCommerceSubscriptionCreateItemV2[] Items { get; set; }

    /// <summary>
    /// The renewal period of the subscription. Provide it here, or in the <see cref="AdvancedCommerceSubscriptionCreateItemV2.Period"/> of the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("period")]
    public AdvancedCommercePeriod? Period { get; set; }

    /// <summary>
    /// The Apple ID of the principal app of a bundle. It's required for a bundle,
    /// and it needs to match the <see cref="AdvancedCommerceCreateBundleItem.AppAppleId"/> of at least one of the bundle's items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("principalAppAppleId")]
    public long? PrincipalAppAppleId { get; set; }

    /// <summary>
    /// The App Store storefront of the subscription.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storefront")]
    public string? Storefront { get; set; }

    /// <summary>
    /// The tax code for the subscription. Provide it here, or in the <see cref="AdvancedCommerceSubscriptionCreateItemV2.TaxCode"/> of the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taxCode")]
    public string? TaxCode { get; set; }
}
