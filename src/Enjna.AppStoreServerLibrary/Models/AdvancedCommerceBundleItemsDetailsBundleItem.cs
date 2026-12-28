using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// An item of a bundle.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/bundleitemsdetailsbundleitem"/>
public sealed class AdvancedCommerceBundleItemsDetailsBundleItem
{
    /// <summary>
    /// The SKU of the item.
    /// </summary>
    [JsonPropertyName("SKU")]
    public string? Sku { get; set; }

    /// <summary>
    /// The Apple ID of the app that the item belongs to.
    /// </summary>
    [JsonPropertyName("appAppleId")]
    public long? AppAppleId { get; set; }

    /// <summary>
    /// The product identifier of the item in App Store Connect.
    /// </summary>
    [JsonPropertyName("appleProductId")]
    public string? AppleProductId { get; set; }

    /// <summary>
    /// The description of the item, which customers don't see.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// The name of the item that customers see.
    /// </summary>
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; set; }

    /// <summary>
    /// The price of the item within the bundle, in milliunits.
    /// </summary>
    [JsonPropertyName("price")]
    public long? Price { get; set; }

    /// <summary>
    /// The tax code for the item.
    /// </summary>
    [JsonPropertyName("taxCode")]
    public string? TaxCode { get; set; }
}
