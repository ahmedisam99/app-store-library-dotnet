using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The value of a metric for one version of the app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/xcodemetrics/productdata-data.dictionary/metriccategories-data.dictionary/metrics-data.dictionary/datasets-data.dictionary/points-data.dictionary"/>
public sealed class XcodeMetricsProductDataMetricCategoriesMetricsDatasetsPoints
{
    /// <summary>
    /// The version of the app.
    /// </summary>
    [JsonPropertyName("version")]
    public string? Version { get; set; }

    /// <summary>
    /// The value of the metric, in the metric's unit.
    /// </summary>
    [JsonPropertyName("value")]
    public double? Value { get; set; }

    /// <summary>
    /// The estimated margin of error. It is present only when there is enough data to report the
    /// metric, but not enough for it to be accurate.
    /// </summary>
    [JsonPropertyName("errorMargin")]
    public double? ErrorMargin { get; set; }

    /// <summary>
    /// How much each metric subtype contributes to the value. Apple documents a single object here
    /// and describes several, so this library reads either.
    /// </summary>
    [JsonPropertyName("percentageBreakdown")]
    [JsonConverter(typeof(JsonSingleOrArrayConverter<XcodeMetricsProductDataMetricCategoriesMetricsDatasetsPointsPercentageBreakdown>))]
    public XcodeMetricsProductDataMetricCategoriesMetricsDatasetsPointsPercentageBreakdown[]? PercentageBreakdown { get; set; }

    /// <summary>
    /// How Apple classifies the value, such as <c>good</c>, <c>fair</c>, or <c>poor</c>.
    /// </summary>
    [JsonPropertyName("goal")]
    public string? Goal { get; set; }
}
