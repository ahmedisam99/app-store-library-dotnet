using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// A subscription to include in a bundle that a customer purchases.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/bundleitem"/>
public sealed class AdvancedCommerceCreateBundleItem
{
    /// <summary>
    /// The product identifier of an in-app purchase product you manage in your own system. Maximum length: 128 characters.
    /// </summary>
    [JsonPropertyName("SKU")]
    public required string Sku { get; set; }

    /// <summary>
    /// The Apple ID of the app that the item belongs to. If you set it, also set <see cref="AppleProductId"/>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appAppleId")]
    public long? AppAppleId { get; set; }

    /// <summary>
    /// The product identifier of the item in App Store Connect.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appleProductId")]
    public string? AppleProductId { get; set; }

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
    /// The transaction identifier of the standalone subscription that the item replaces. It can't identify a bundle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("previousTransactionId")]
    public string? PreviousTransactionId { get; set; }

    /// <summary>
    /// The price of the item within the bundle, in milliunits.
    /// </summary>
    [JsonPropertyName("price")]
    public required long Price { get; set; }

    /// <summary>
    /// The tax code for the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taxCode")]
    public string? TaxCode { get; set; }
}
