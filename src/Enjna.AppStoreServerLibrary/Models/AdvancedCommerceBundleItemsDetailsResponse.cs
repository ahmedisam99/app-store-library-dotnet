using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// A response that contains the bundles in a subscription.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/bundleitemsdetailsresponse"/>
public sealed class AdvancedCommerceBundleItemsDetailsResponse
{
    /// <summary>
    /// The bundles, with the items of each.
    /// </summary>
    [JsonPropertyName("items")]
    public AdvancedCommerceBundleItemsDetailsItem[]? Items { get; set; }
}
