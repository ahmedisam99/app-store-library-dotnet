using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The values of a metric for each version of the app, for one device type and percentile.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/xcodemetrics/productdata-data.dictionary/metriccategories-data.dictionary/metrics-data.dictionary/datasets-data.dictionary"/>
public sealed class XcodeMetricsProductDataMetricCategoriesMetricsDatasets
{
    /// <summary>
    /// The device type and percentile the values belong to.
    /// </summary>
    [JsonPropertyName("filterCriteria")]
    public XcodeMetricsProductDataMetricCategoriesMetricsDatasetsFilterCriteria? FilterCriteria { get; set; }

    /// <summary>
    /// The values, one entry per version of the app.
    /// </summary>
    [JsonPropertyName("points")]
    public XcodeMetricsProductDataMetricCategoriesMetricsDatasetsPoints[]? Points { get; set; }

    /// <summary>
    /// The value Apple recommends the app aim for, once it has enough information to set one.
    /// </summary>
    [JsonPropertyName("recommendedMetricGoal")]
    public XcodeMetricsProductDataMetricCategoriesMetricsDatasetsRecommendedMetricGoal? RecommendedMetricGoal { get; set; }
}
