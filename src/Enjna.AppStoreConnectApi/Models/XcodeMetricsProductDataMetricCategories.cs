using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The metrics of one category.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/xcodemetrics/productdata-data.dictionary/metriccategories-data.dictionary"/>
public sealed class XcodeMetricsProductDataMetricCategories
{
    /// <summary>
    /// The category.
    /// </summary>
    [JsonPropertyName("identifier")]
    public MetricCategory? Identifier { get; set; }

    /// <summary>
    /// The metrics in the category.
    /// </summary>
    [JsonPropertyName("metrics")]
    public XcodeMetricsProductDataMetricCategoriesMetrics[]? Metrics { get; set; }
}
