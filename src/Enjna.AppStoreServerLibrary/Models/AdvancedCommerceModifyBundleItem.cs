using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// A subscription to add to, change in, or keep in a bundle.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/modifybundleitem"/>
public sealed class AdvancedCommerceModifyBundleItem
{
    /// <summary>
    /// The current SKU of the item. Maximum length: 128 characters.
    /// </summary>
    [JsonPropertyName("currentSKU")]
    public required string CurrentSku { get; set; }

    /// <summary>
    /// The new SKU of the item. Maximum length: 128 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SKU")]
    public string? Sku { get; set; }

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
    /// The transaction identifier of the standalone subscription that the item replaces.
    /// Provide it only for an item that you're adding to the bundle.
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
