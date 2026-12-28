using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The metrics of an app on one platform.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/xcodemetrics/productdata-data.dictionary"/>
public sealed class XcodeMetricsProductData
{
    /// <summary>
    /// The platform the metrics come from, such as <c>iOS</c>. Apple writes it differently here
    /// than in <c>filter[platform]</c>, which takes <c>IOS</c>.
    /// </summary>
    [JsonPropertyName("platform")]
    public string? Platform { get; set; }

    /// <summary>
    /// The metrics, one entry per category.
    /// </summary>
    [JsonPropertyName("metricCategories")]
    public XcodeMetricsProductDataMetricCategories[]? MetricCategories { get; set; }
}
