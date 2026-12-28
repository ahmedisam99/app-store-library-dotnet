using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// A bundle and the items it contains.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/bundleitemsdetailsitem"/>
public sealed class AdvancedCommerceBundleItemsDetailsItem
{
    /// <summary>
    /// The SKU of the bundle.
    /// </summary>
    [JsonPropertyName("SKU")]
    public string? Sku { get; set; }

    /// <summary>
    /// The items of the bundle.
    /// </summary>
    [JsonPropertyName("bundleItems")]
    public AdvancedCommerceBundleItemsDetailsBundleItem[]? BundleItems { get; set; }

    /// <summary>
    /// Whether the items of the bundle can become standalone subscriptions.
    /// </summary>
    [JsonPropertyName("isUnbundleable")]
    public bool? IsUnbundleable { get; set; }
}
