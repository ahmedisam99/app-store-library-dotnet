using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// The version 2 request body you use to migrate a subscription from In-App Purchase to the Advanced Commerce API.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/subscriptionmigraterequest"/>
public sealed class AdvancedCommerceSubscriptionMigrateRequestV2 : AdvancedCommerceRequest
{
    /// <summary>
    /// The description of the subscription, which customers don't see. Maximum length: 45 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// The name of the subscription that customers see. Maximum length: 30 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; set; }

    /// <summary>
    /// One or more SKUs that are included in the subscription.
    /// </summary>
    [JsonPropertyName("items")]
    public required AdvancedCommerceSubscriptionMigrateItemV2[] Items { get; set; }

    /// <summary>
    /// The items that renew at the next renewal period, if they differ from <see cref="Items"/>.
    /// Provide them if the customer has a pending downgrade or crossgrade.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("renewalItems")]
    public AdvancedCommerceSubscriptionMigrateItemV2[]? RenewalItems { get; set; }

    /// <summary>
    /// The App Store storefront of the subscription.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storefront")]
    public string? Storefront { get; set; }

    /// <summary>
    /// Your generic product ID for an auto-renewable subscription, which you configure in App Store Connect.
    /// </summary>
    [JsonPropertyName("targetProductId")]
    public required string TargetProductId { get; set; }

    /// <summary>
    /// The tax code for the subscription.
    /// </summary>
    [JsonPropertyName("taxCode")]
    public required string TaxCode { get; set; }
}
