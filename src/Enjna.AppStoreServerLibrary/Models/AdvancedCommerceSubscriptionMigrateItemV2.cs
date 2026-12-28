using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// The SKU, description, and display name to use for a migrated item, in a version 2 request.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/subscriptionmigrateitem"/>
public sealed class AdvancedCommerceSubscriptionMigrateItemV2
{
    /// <summary>
    /// The SKU to use for the migrated item. Maximum length: 128 characters.
    /// </summary>
    [JsonPropertyName("SKU")]
    public required string Sku { get; set; }

    /// <summary>
    /// The subscriptions in the bundle. Only the sandbox environment supports bundles.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bundleItems")]
    public AdvancedCommerceMigrateBundleItem[]? BundleItems { get; set; }

    /// <summary>
    /// A description of the product that customers don't see. Maximum length: 45 characters.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description { get; set; }

    /// <summary>
    /// The product name that customers see. Maximum length: 30 characters.
    /// </summary>
    [JsonPropertyName("displayName")]
    public required string DisplayName { get; set; }

    /// <summary>
    /// The mini app partners to associate with the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("partners")]
    public AdvancedCommercePartner[]? Partners { get; set; }
}
