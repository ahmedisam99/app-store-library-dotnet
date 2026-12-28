using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// One metric, such as the launch time, with its measurements.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/xcodemetrics/productdata-data.dictionary/metriccategories-data.dictionary/metrics-data.dictionary"/>
public sealed class XcodeMetricsProductDataMetricCategoriesMetrics
{
    /// <summary>
    /// The identifier of the metric within its category, such as <c>launchTime</c>.
    /// </summary>
    [JsonPropertyName("identifier")]
    public string? Identifier { get; set; }

    /// <summary>
    /// The unit the values are measured in.
    /// </summary>
    [JsonPropertyName("unit")]
    public XcodeMetricsProductDataMetricCategoriesMetricsUnit? Unit { get; set; }

    /// <summary>
    /// The measurements, one entry per device type and percentile.
    /// </summary>
    [JsonPropertyName("datasets")]
    public XcodeMetricsProductDataMetricCategoriesMetricsDatasets[]? Datasets { get; set; }
}
