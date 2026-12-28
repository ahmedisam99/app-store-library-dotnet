using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The device type and percentile that a set of metric values belongs to.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/xcodemetrics/productdata-data.dictionary/metriccategories-data.dictionary/metrics-data.dictionary/datasets-data.dictionary/filtercriteria-data.dictionary"/>
public sealed class XcodeMetricsProductDataMetricCategoriesMetricsDatasetsFilterCriteria
{
    /// <summary>
    /// The percentile of people the values describe, such as <c>percentile.fifty</c> for a typical
    /// experience, or <c>percentile.ninety</c> for the highest or lowest values.
    /// </summary>
    [JsonPropertyName("percentile")]
    public string? Percentile { get; set; }

    /// <summary>
    /// The device type, such as <c>all_iphones</c>.
    /// </summary>
    [JsonPropertyName("device")]
    public string? Device { get; set; }

    /// <summary>
    /// The name to show for the device type, such as <c>All iPhones</c>.
    /// </summary>
    [JsonPropertyName("deviceMarketingName")]
    public string? DeviceMarketingName { get; set; }
}
