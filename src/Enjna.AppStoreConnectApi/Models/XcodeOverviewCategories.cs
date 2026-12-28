using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The metrics of one category in a performance overview.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/xcodeoverview/categories-data.dictionary"/>
public sealed class XcodeOverviewCategories
{
    /// <summary>
    /// The identifier of the category. Apple documents no list of values for it, unlike
    /// <see cref="XcodeMetricsProductDataMetricCategories.Identifier"/>.
    /// </summary>
    [JsonPropertyName("identifier")]
    public string? Identifier { get; set; }

    /// <summary>
    /// The name to show for the category.
    /// </summary>
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; set; }

    /// <summary>
    /// The metrics in the category.
    /// </summary>
    [JsonPropertyName("sections")]
    public XcodeOverviewCategoriesSections[]? Sections { get; set; }
}
